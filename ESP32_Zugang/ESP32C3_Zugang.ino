#include <WiFi.h>
#include <HTTPClient.h>
#include <SPI.h>
#include <MFRC522.h>
#include <Wire.h>
#include <U8g2lib.h>
#include <Adafruit_NeoPixel.h>
#include <WebServer.h>
#include <Preferences.h>
#include <vector>

// Each instance must be configured with the name of the device is controlling access to
const char BuZ_DEVICE[] = "Bandsäge";

// The following three variable define how the access point communicates with the host system
//const char WIFI_SSID[] = "NuF-Team";
//const char WIFI_PASSWORD[] = "74684900175801874942";
//const char HOST_URL[] = "http://192.168.178.78:5080/api/parse";

// The following definitions are only relevant for development purposes and should be removed in production!
const char WIFI_SSID[] = "FRITZ!Box 6591 Cable YC"; // Private
const char WIFI_PASSWORD[] = "01375639853553665919"; // Private
const char HOST_URL[] = "http://192.168.178.60:5080/api/parse"; // Private

// These constants define the pin assignments of the ESP32C3 - wiring of access points must respect this layout!
const uint8_t RC522_SCK_PIN = 9;
const uint8_t RC522_MISO_PIN = 5;
const uint8_t RC522_MOSI_PIN = 6;
const uint8_t RC522_SS_PIN = 7;
const uint8_t RC522_RST_PIN = 10;
const uint8_t OLED_SDA_PIN = 0;
const uint8_t OLED_SCL_PIN = 1;
const uint8_t BUZZER_PIN = 3;
const uint8_t LED_STRIP_PIN = 2;
const uint8_t SSR_PIN = 8;
const uint8_t OUT_OF_SERVICE_PIN = 21;

// These constants control the behaviour of the human interface 
const uint16_t LED_COUNT = 16;
const uint8_t LED_BRIGHTNESS = 32;
const unsigned long LED_FRAME_MS = 50;
const unsigned long STATUS_BURST_MS = 1000;
const uint8_t OLED_ADDRESS = 0x3C;
const uint8_t OLED_WIDTH = 128;
const uint8_t OLED_HEIGHT = 64;
const uint8_t OLED_CHARS_PER_LINE = 21;
const uint8_t OLED_MAX_BODY_LINES = 6;
const unsigned long CARD_REMOVED_TIMEOUT_MS = 1000;
const unsigned long WIFI_SCAN_RESULT_MS = 3000;

// Initalisation of the token reader, OLED display and the LED ring
MFRC522 mfrc522(RC522_SS_PIN, RC522_RST_PIN);
U8G2_SSD1309_128X64_NONAME0_F_HW_I2C display(U8G2_R0, U8X8_PIN_NONE, OLED_SCL_PIN, OLED_SDA_PIN);
Adafruit_NeoPixel ledStrip(LED_COUNT, LED_STRIP_PIN, NEO_GRB + NEO_KHZ800);

// Variables used to control the token reader
String lastUid;
unsigned long lastCardSeen = 0;
unsigned long presentSince = 0;
unsigned long responseHoldUntil = 0;
bool accessDenied = false;
long shownSeconds = -1;
bool lastWasMaster = false;
bool serverSessionOpen = false;
bool serviceLockActive = false;
bool waitForCardRemoval = false;
bool terminationFailed = false;
unsigned long noCardSince = 0;

// Variables used to manage the master token UIDs
std::vector<String> masterTokens;
WebServer server(80);
Preferences preferences;

// Manage a WiFi signal strength indicator
uint8_t wifiBars = 0;
unsigned long lastWifiIndicatorUpdate = 0;

// Establish a WiFi connection to the BuZ host
bool connectWifi() {
	WiFi.mode(WIFI_STA);
	if (!WiFi.setAutoReconnect(false)) {
		Serial.println("WLAN: Automatische Wiederverbindung konnte nicht deaktiviert werden");
	}
	WiFi.disconnect();
	wifiBars = 0;
	showMessage("WLAN", String("Suche nach:\n") + WIFI_SSID);

	int16_t count = WiFi.scanNetworks(true);
	while (count == WIFI_SCAN_RUNNING) {
		if (digitalRead(OUT_OF_SERVICE_PIN) == HIGH) {
			digitalWrite(SSR_PIN, LOW);
			return false;
		}
		delay(50);
		count = WiFi.scanComplete();
	}

	bool found = false;
	int32_t bestRssi = 0;
	for (int i = 0; i < count && i < 256; i++) {
		if (WiFi.SSID(i) == WIFI_SSID) {
			int32_t rssi = WiFi.RSSI(i);
			if (!found || rssi > bestRssi) bestRssi = rssi;
			found = true;
		}
	}
	WiFi.scanDelete();
	if (count < 0) {
		Serial.printf("WLAN: Suche fehlgeschlagen (%d)\n", count);
		showMessage("WLAN", "Suche fehlgeschlagen\nVerbinde trotzdem");
	}
	else if (found) {
		Serial.printf("WLAN gefunden: %ld dBm\n", (long)bestRssi);
		showMessage("WLAN", String("Gefunden:\n") + WIFI_SSID + "\nSignal: " + String(bestRssi) + " dBm");
	}
	else {
		Serial.println("WLAN: Netzwerk bei Suche nicht gefunden");
		showMessage("WLAN", String("Nicht gefunden:\n") + WIFI_SSID + "\nVerbinde trotzdem");
	}

	unsigned long start = millis();
	while (millis() - start < WIFI_SCAN_RESULT_MS) {
		if (digitalRead(OUT_OF_SERVICE_PIN) == HIGH) {
			digitalWrite(SSR_PIN, LOW);
			return false;
		}
		delay(50);
	}
	showMessage("WLAN", String("Verbinde mit ") + WIFI_SSID);
	WiFi.begin(WIFI_SSID, WIFI_PASSWORD);
	start = millis();
	while (WiFi.status() != WL_CONNECTED && millis() - start < 15000) {
		if (digitalRead(OUT_OF_SERVICE_PIN) == HIGH) {
			digitalWrite(SSR_PIN, LOW);
			return false;
		}
		delay(50);
	}
	if (WiFi.status() == WL_CONNECTED) {
		showMessage("WLAN", "Verbunden: " + WiFi.localIP().toString());
		return true;
	}
	showMessage("WLAN", "Verbindung fehlgeschlagen");
	return false;
}

void drawWifiIndicator() {
	display.setDrawColor(0);
	display.drawBox(112, 0, 16, 10);
	display.setDrawColor(1);
	if (wifiBars == 0) {
		display.drawLine(116, 2, 123, 9);
		display.drawLine(123, 2, 116, 9);
	}
	else {
		for (uint8_t i = 0; i < wifiBars; i++) {
			uint8_t height = 2 + i * 2;
			display.drawBox(114 + i * 3, 10 - height, 2, height);
		}
	}
}

void refreshWifiIndicator() {
	unsigned long now = millis();
	if (now - lastWifiIndicatorUpdate < 1000) return;
	lastWifiIndicatorUpdate = now;
	uint8_t bars = 0;
	if (WiFi.status() == WL_CONNECTED) {
		long rssi = WiFi.RSSI();
		bars = rssi >= -55 ? 4 : rssi >= -65 ? 3 : rssi >= -75 ? 2 : 1;
	}
	if (bars != wifiBars) {
		wifiBars = bars;
		drawWifiIndicator();
		display.sendBuffer();
	}
}

// Logic to display messages in the OLED
void showMessage(const String& title, const String& text) {
	display.clearBuffer();
	display.setDrawColor(1);
	display.setFont(u8g2_font_5x8_tf);
	display.setClipWindow(0, 0, 112, OLED_HEIGHT);
	display.drawStr(0, 7, title.c_str());
	display.setMaxClipWindow();
	int lines = 0;
	int column = 0;
	for (size_t i = 0; i < text.length() && lines < OLED_MAX_BODY_LINES; i++) {
		char c = text[i];
		if (c == '\n' || c == '\r' || column >= OLED_CHARS_PER_LINE) {
			if (c == '\n' || c == '\r') {
				if (column == 0 && c == '\r') continue;
			}
			lines++;
			column = 0;
			if (c == '\n' || c == '\r' || lines >= OLED_MAX_BODY_LINES) continue;
		}
		display.drawGlyph(column * 6, 19 + lines * 8, (c < 32 || (uint8_t)c > 126) ? '?' : c);
		column++;
	}
	drawWifiIndicator();
	display.sendBuffer();
}

// Convert a token's UID to hexadecimal to improve readability 
String uidToHex(const MFRC522::Uid& uid) {
	String result;
	for (byte i = 0; i < uid.size; i++) {
		if (uid.uidByte[i] < 0x10) result += '0';
		result += String(uid.uidByte[i], HEX);
	}
	result.toUpperCase();
	return result;
}

// Logic to manage master token UIDs to the non-volatile memory
void parseTokens(const String& body, std::vector<String>& out) {
	out.clear();
	int start = body.indexOf('[');
	int end = start < 0 ? -1 : body.indexOf(']', start);
	if (start < 0 || end < 0) return;
	int pos = start;
	while (true) {
		int q1 = body.indexOf('"', pos);
		if (q1 < 0 || q1 > end) break;
		int q2 = body.indexOf('"', q1 + 1);
		if (q2 < 0 || q2 > end) break;
		String token = body.substring(q1 + 1, q2);
		token.toUpperCase();
		out.push_back(token);
		pos = q2 + 1;
	}
}

void loadMasterTokens() {
	preferences.begin("offline", true);
	String stored = preferences.getString("tokens", "");
	preferences.end();
	masterTokens.clear();
	int pos = 0;
	while (pos < stored.length()) {
		int nl = stored.indexOf('\n', pos);
		if (nl < 0) nl = stored.length();
		if (nl > pos) masterTokens.push_back(stored.substring(pos, nl));
		pos = nl + 1;
	}
}

bool isMasterToken(const String& uid) {
	for (const String& token : masterTokens) {
		if (token == uid) return true;
	}
	return false;
}

void handleMasterTokens() {
	std::vector<String> tokens;
	parseTokens(server.arg("plain"), tokens);
	String stored;
	for (const String& token : tokens) {
		stored += token + '\n';
	}
	preferences.begin("offline", false);
	preferences.putString("tokens", stored);
	preferences.end();
	masterTokens = tokens;
	server.send(200, "application/json", "{\"status\":\"ok\",\"count\":" + String(masterTokens.size()) + "}");
	Serial.println("Master-Tokens aktualisiert: " + String(masterTokens.size()));
}

// Logic to control the LED ring
unsigned long lastLedFrame = 0;
unsigned long statusBurstStarted = 0;
bool statusBurstActive = false;
bool statusApproved = false;

void updateStatusBurst() {
	if (!statusBurstActive) return;
	unsigned long elapsed = millis() - statusBurstStarted;
	if (elapsed >= STATUS_BURST_MS) {
		ledStrip.fill(ledStrip.Color(statusApproved ? 0 : 255, statusApproved ? 255 : 0, 0));
		ledStrip.show();
		statusBurstActive = false;
		return;
	}
	if (millis() - lastLedFrame < LED_FRAME_MS) return;
	lastLedFrame = millis();
	const uint8_t tailLength = 5;
	const uint8_t tailIntensity[tailLength] = { 255, 140, 75, 35, 15 };
	uint16_t head = (elapsed / LED_FRAME_MS) % LED_COUNT;
	ledStrip.clear();
	for (uint8_t trail = 0; trail < tailLength; trail++) {
		uint16_t pixel = (head + LED_COUNT - trail) % LED_COUNT;
		uint8_t intensity = tailIntensity[trail];
		ledStrip.setPixelColor(pixel, ledStrip.Color(
			statusApproved ? 0 : intensity,
			statusApproved ? intensity : 0,
			0));
	}
	ledStrip.show();
}

void startStatusBurst(bool approved) {
	statusApproved = approved;
	statusBurstActive = true;
	statusBurstStarted = millis();
	lastLedFrame = statusBurstStarted - LED_FRAME_MS;
	updateStatusBurst();
}

void startIdleStrip() {
	statusBurstActive = false;
	ledStrip.clear();
	ledStrip.show();
}

void setStripColor(uint8_t red, uint8_t green, uint8_t blue) {
	ledStrip.fill(ledStrip.Color(red, green, blue));
	ledStrip.show();
}

// Logic to control the buzzer
void playTone(unsigned int freq, unsigned long ms) {
	if (freq == 0) {
		ledcWriteTone(BUZZER_PIN, 0);
	}
	else if (ledcWriteTone(BUZZER_PIN, freq) == 0) {
		Serial.println("Summer: Ton konnte nicht gestartet werden");
	}
	unsigned long started = millis();
	while (millis() - started < ms) {
		updateStatusBurst();
		delay(10);
	}
	ledcWriteTone(BUZZER_PIN, 0);
}

void playTriumph() {
	playTone(523, 120);
	playTone(659, 120);
	playTone(784, 120);
	playTone(1047, 200);
	playTone(784, 100);
	playTone(1047, 450);
}

void playBaah() {
	const unsigned long duration = 1000;
	const unsigned long step = 10;
	for (unsigned long t = 0; t < duration; t += step) {
		unsigned int freq = 440 - (200 * t) / duration;
		freq += ((t / 80) % 2) ? 25 : -25;
		playTone(freq, step);
	}
	playTone(0, 150);
}

// Access control logic: ask BuZ if this user (token UID) is valid
bool sendRequest(const String& aktion, const String& geraet, const String& tokenId) {
	String body = "{\"Aktion\":\"" + aktion + "\",\"Gerät\":\"" + geraet + "\",\"TokenId\":\"" + tokenId + "\"}";
	Serial.println("HTTP POST");
	Serial.println(body);
	//showMessage("Zugang", "Anfrage wird gesendet...");
	HTTPClient http;
	http.begin(HOST_URL);
	http.addHeader("Content-Type", "application/json; charset=utf-8");
	int statusCode = http.POST(body);
	String response = statusCode > 0 ? http.getString() : http.errorToString(statusCode);
	http.end();

	String title = statusCode > 0 ? "HTTP " + String(statusCode) : "Fehler";
	bool successful = statusCode >= 200 && statusCode < 300;
	bool approved = successful && response.indexOf("Zugang gestattet") >= 0;
	if (aktion == "Zugangsanfrage") {
		serverSessionOpen = approved;
		accessDenied = !approved;
		if (approved && digitalRead(OUT_OF_SERVICE_PIN) == LOW) {
			digitalWrite(SSR_PIN, HIGH);
		}
		startStatusBurst(approved);
		drawSmiley(approved);
		if (approved) {
			playTriumph();
		}
		else {
			playBaah();
		}
	}
	shownSeconds = -1;
	Serial.println(title);
	Serial.println(response);
	return successful;
}

void updateTimer() {
	if (accessDenied || millis() < responseHoldUntil) return;
	long elapsed = (millis() - presentSince) / 1000;
	if (elapsed == shownSeconds) return;
	shownSeconds = elapsed;

	char buf[10];
	snprintf(buf, sizeof(buf), "%02ld:%02ld", elapsed / 60, elapsed % 60);
	display.clearBuffer();
	display.setDrawColor(1);
	display.setFont(u8g2_font_5x8_tf);
	display.drawStr(0, 7, "Zeit auf dem Geraet");
	display.setFont(u8g2_font_logisoso24_tn);
	display.drawStr(0, 46, buf);
	drawWifiIndicator();
	display.sendBuffer();
}

void endCurrentSession() {
	digitalWrite(SSR_PIN, LOW);
	if (serverSessionOpen) {
		serverSessionOpen = false;
		if (!sendRequest("Zugangsbeendigung", BuZ_DEVICE, lastUid)) {
			terminationFailed = true;
			Serial.println("Sitzungsende fehlgeschlagen: manuelle Pruefung erforderlich");
		}
	}
	accessDenied = false;
	lastWasMaster = false;
	lastUid = "";
}

// Logic for the OLED display
const uint8_t RIPPLE_COUNT = 4;
const uint8_t RIPPLE_MAX_RADIUS = 36;
struct Ripple {
	int16_t x;
	int16_t y;
	uint8_t radius;
	bool active;
};
Ripple ripples[RIPPLE_COUNT];

void showRipples() {
	static unsigned long lastFrame = 0;
	if (millis() - lastFrame < 80) return;
	lastFrame = millis();
	for (uint8_t i = 0; i < RIPPLE_COUNT; i++) {
		if (!ripples[i].active && random(4) == 0) {
			ripples[i] = { (int16_t)random(OLED_WIDTH), (int16_t)random(14, OLED_HEIGHT), 1, true };
		}
	}
	display.clearBuffer();
	display.setDrawColor(1);
	for (uint8_t i = 0; i < RIPPLE_COUNT; i++) {
		if (!ripples[i].active) continue;
		display.drawCircle(ripples[i].x, ripples[i].y, ripples[i].radius);
		ripples[i].radius += 2;
		if (ripples[i].radius > RIPPLE_MAX_RADIUS) ripples[i].active = false;
	}
	drawWifiIndicator();
	display.sendBuffer();
}

void drawSmiley(bool happy) {
	display.clearBuffer();
	display.setDrawColor(1);
	display.drawCircle(64, 32, 30);
	display.drawDisc(50, 24, 4);
	display.drawDisc(78, 24, 4);
	for (int16_t dx = -18; dx < 18; dx++) {
		int16_t y1 = !happy ? 34 + (dx * dx) / 24 : 50 - (dx * dx) / 24;
		int16_t y2 = !happy ? 34 + ((dx + 1) * (dx + 1)) / 24 : 50 - ((dx + 1) * (dx + 1)) / 24;
		display.drawLine(64 + dx, y1, 64 + dx + 1, y2);
		display.drawLine(64 + dx, y1 + 1, 64 + dx + 1, y2 + 1);
	}
	drawWifiIndicator();
	display.sendBuffer();
}

void showOutOfService() {
	display.clearBuffer();
	display.setDrawColor(1);
	for (uint8_t offset = 0; offset < 4; offset++) {
		display.drawLine(0, offset, OLED_WIDTH - 1 - offset, OLED_HEIGHT - 1);
		display.drawLine(OLED_WIDTH - 1, offset, offset, OLED_HEIGHT - 1);
	}
	drawWifiIndicator();
	display.sendBuffer();
}

bool offlineServicesStarted = false;

void startOfflineServices() {
	if (offlineServicesStarted) return;
	loadMasterTokens();
	server.on("/api/MasterTokens", HTTP_POST, handleMasterTokens);
	server.begin();
	offlineServicesStarted = true;
}

// Initialisation of all the components
void setup() {
	pinMode(OUT_OF_SERVICE_PIN, INPUT_PULLDOWN);
	digitalWrite(SSR_PIN, LOW);
	pinMode(SSR_PIN, OUTPUT);
	Serial.begin(115200);

	ledStrip.begin();
	ledStrip.setBrightness(LED_BRIGHTNESS);
	ledStrip.clear();
	ledStrip.show();
	if (!Wire.begin(OLED_SDA_PIN, OLED_SCL_PIN)) {
		Serial.println("OLED: I2C-Initialisierung fehlgeschlagen");
		while (true) delay(1000);
	}
	Wire.beginTransmission(OLED_ADDRESS);
	if (Wire.endTransmission() != 0) {
		Serial.println("SSD1309 unter I2C-Adresse nicht gefunden");
		while (true) delay(1000);
	}
	display.setI2CAddress(OLED_ADDRESS << 1);
	display.begin();
	if (!ledcAttach(BUZZER_PIN, 1000, 10)) {
		Serial.println("Summer: PWM-Initialisierung fehlgeschlagen");
	}
	SPI.begin(RC522_SCK_PIN, RC522_MISO_PIN, RC522_MOSI_PIN, RC522_SS_PIN);
	mfrc522.PCD_Init();
	if (connectWifi()) {
		startOfflineServices();
	}
	startIdleStrip();
}

// The main loop - handle a token when it is presented
void loop() {
	if (digitalRead(OUT_OF_SERVICE_PIN) == HIGH) {
		digitalWrite(SSR_PIN, LOW);
		if (!serviceLockActive) {
			serviceLockActive = true;
			waitForCardRemoval = true;
			noCardSince = 0;
			statusBurstActive = false;
			setStripColor(255, 0, 0);
			showOutOfService();
			endCurrentSession();
		}
		refreshWifiIndicator();
		if (offlineServicesStarted) server.handleClient();
		delay(50);
		return;
	}
	refreshWifiIndicator();
	if (serviceLockActive) {
		serviceLockActive = false;
		startIdleStrip();
	}
	if (terminationFailed) {
		digitalWrite(SSR_PIN, LOW);
		showMessage("Sitzungsende Fehler", "Manuell pruefen, dann neu starten");
		delay(500);
		return;
	}
	if (waitForCardRemoval) {
		static int lastReaderStatus = -1;
		byte version = mfrc522.PCD_ReadRegister(MFRC522::VersionReg);
		if (version == 0x00 || version == 0xFF) {
			noCardSince = 0;
			if (lastReaderStatus != 256 + version) {
				Serial.print("RFID-Leser nicht erreichbar, VersionReg: 0x");
				Serial.println(version, HEX);
				lastReaderStatus = 256 + version;
			}
			showMessage("RFID Fehler", "Leser und SPI pruefen");
		}
		else {
			byte atqa[2];
			byte atqaSize = sizeof(atqa);
			MFRC522::StatusCode status = mfrc522.PICC_WakeupA(atqa, &atqaSize);
			if (lastReaderStatus != status) {
				Serial.print("RFID Kartenpruefung: ");
				Serial.println(mfrc522.GetStatusCodeName(status));
				lastReaderStatus = status;
			}
			if (status == MFRC522::STATUS_TIMEOUT) {
				if (noCardSince == 0) noCardSince = millis();
				if (millis() - noCardSince >= CARD_REMOVED_TIMEOUT_MS) {
					waitForCardRemoval = false;
					lastReaderStatus = -1;
					startIdleStrip();
				}
				else {
					showMessage("RFID", "Pruefe Kartenentfernung");
				}
			}
			else {
				noCardSince = 0;
				if (status == MFRC522::STATUS_OK) mfrc522.PICC_HaltA();
				if (status == MFRC522::STATUS_OK || status == MFRC522::STATUS_COLLISION) {
					showMessage("Ausser Betrieb", "Karte entfernen");
				}
				else {
					showMessage("RFID Fehler", "Leser und SPI pruefen");
				}
			}
		}
		delay(50);
		return;
	}
	if (WiFi.status() != WL_CONNECTED) {
		if (connectWifi()) {
			startOfflineServices();
		}
	}
	if (offlineServicesStarted) {
		server.handleClient();
	}
	if (mfrc522.PICC_IsNewCardPresent() && mfrc522.PICC_ReadCardSerial()) {
		String uid = uidToHex(mfrc522.uid);
		lastCardSeen = millis();

		if (uid != lastUid) {
			if (lastUid.length() > 0) {
				endCurrentSession();
				if (terminationFailed || digitalRead(OUT_OF_SERVICE_PIN) == HIGH) return;
			}
			lastUid = uid;
			presentSince = millis();
			lastWasMaster = isMasterToken(uid);
			setStripColor(0, 0, 0);
			if (lastWasMaster) {
				accessDenied = false;
				if (digitalRead(OUT_OF_SERVICE_PIN) == LOW) digitalWrite(SSR_PIN, HIGH);
				startStatusBurst(true);
				drawSmiley(true);
				playTriumph();
				shownSeconds = -1;
			}
			else {
				sendRequest("Zugangsanfrage", BuZ_DEVICE, uid);
			}
		}
		mfrc522.PICC_HaltA();
		mfrc522.PCD_StopCrypto1();
	}
	else if (lastUid.length() > 0) {
		byte atqa[2];
		byte atqaSize = sizeof(atqa);
		if (mfrc522.PICC_WakeupA(atqa, &atqaSize) == MFRC522::STATUS_OK) {
			lastCardSeen = millis();
			mfrc522.PICC_HaltA();
		}
		else if (millis() - lastCardSeen > CARD_REMOVED_TIMEOUT_MS) {
			setStripColor(0, 0, 0);
			endCurrentSession();
			startIdleStrip();
		}
	}
	if (lastUid.length() > 0) {
		updateStatusBurst();
		updateTimer();
	}
	else if (!accessDenied && millis() >= responseHoldUntil) {
		showRipples();
	}
	delay(50);
}