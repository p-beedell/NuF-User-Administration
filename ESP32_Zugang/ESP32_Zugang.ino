#include <WiFi.h>
#include <HTTPClient.h>
#include <SPI.h>
#include <MFRC522.h>
#include <Wire.h>
#include <Adafruit_GFX.h>
#include <Adafruit_SSD1306.h>
#include <ESPmDNS.h>
#include <WebServer.h>
#include <Preferences.h>
#include <vector>

const char BuZ_DEVICE[] = "Bandsäge";

//const char WIFI_SSID[] = "NuF-Team";
//const char WIFI_PASSWORD[] = "74684900175801874942";
//const char HOST_URL[] = "http://192.168.178.78:5080/api/parse";

const char WIFI_SSID[] = "FRITZ!Box 6591 Cable YC"; // Private
const char WIFI_PASSWORD[] = "01375639853553665919"; // Private
const char HOST_URL[] = "http://192.168.178.84:5080/api/parse"; // Private

const uint8_t RC522_SS_PIN = 5;
const uint8_t RC522_RST_PIN = 27;
const uint8_t OLED_SDA_PIN = 21;
const uint8_t OLED_SCL_PIN = 22;
const uint8_t LED_GREEN_PIN = 2;
const uint8_t LED_RED_PIN = 14;
const uint8_t OUT_OF_SERVICE_PIN = 26;
const uint8_t BUZZER_PIN = 13;
const uint8_t OLED_ADDRESS = 0x3C;
const uint8_t OLED_WIDTH = 128;
const uint8_t OLED_HEIGHT = 64;
const uint8_t OLED_CHARS_PER_LINE = 21;
const uint8_t OLED_MAX_BODY_LINES = 6;
const unsigned long CARD_REMOVED_TIMEOUT_MS = 1000;

MFRC522 mfrc522(RC522_SS_PIN, RC522_RST_PIN);
Adafruit_SSD1306 display(OLED_WIDTH, OLED_HEIGHT, &Wire, -1);

String lastUid;
unsigned long lastCardSeen = 0;
unsigned long presentSince = 0;
unsigned long responseHoldUntil = 0;
bool accessDenied = false;
long shownSeconds = -1;
bool lastWasMaster = false;
std::vector<String> masterTokens;
WebServer server(80);
Preferences preferences;

void showMessage(const String& title, const String& text) {
	display.clearDisplay();
	display.setTextSize(1);
	display.setTextColor(SSD1306_WHITE);
	display.setCursor(0, 0);
	display.println(title);

	int lines = 0;
	int column = 0;
	display.setCursor(0, 12);
	for (size_t i = 0; i < text.length() && lines < OLED_MAX_BODY_LINES; i++) {
		char c = text[i];
		if (c == '\n' || c == '\r' || column >= OLED_CHARS_PER_LINE) {
			if (c == '\n' || c == '\r') {
				if (column == 0 && c == '\r') continue;
			}
			display.println();
			lines++;
			column = 0;
			if (c == '\n' || c == '\r') continue;
		}
		display.print((c < 32 || (uint8_t)c > 126) ? '?' : c);
		column++;
	}
	display.display();
}

bool connectWifi() {
	showMessage("WLAN", String("Verbinde mit ") + WIFI_SSID);
	WiFi.mode(WIFI_STA);
	WiFi.setHostname(BuZ_DEVICE);
	WiFi.begin(WIFI_SSID, WIFI_PASSWORD);
	unsigned long start = millis();
	while (WiFi.status() != WL_CONNECTED && millis() - start < 15000) {
		Serial.println(WiFi.getHostname());
		delay(250);
	}
	if (WiFi.status() == WL_CONNECTED) {
		showMessage("WLAN", "Verbunden: " + WiFi.localIP().toString());
		if (MDNS.begin(BuZ_DEVICE)) {
			Serial.println("mDNS started");
		}
		return true;
	}
	showMessage("WLAN", "Verbindung fehlgeschlagen");
	return false;
}

String uidToHex(const MFRC522::Uid& uid) {
	String result;
	for (byte i = 0; i < uid.size; i++) {
		if (uid.uidByte[i] < 0x10) result += '0';
		result += String(uid.uidByte[i], HEX);
	}
	result.toUpperCase();
	return result;
}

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

void playTone(unsigned int freq, unsigned long ms) {
	if (freq == 0) {
		delay(ms);
		return;
	}
	unsigned long halfPeriodUs = 500000UL / freq;
	unsigned long end = millis() + ms;
	while (millis() < end) {
		digitalWrite(BUZZER_PIN, HIGH);
		delayMicroseconds(halfPeriodUs);
		digitalWrite(BUZZER_PIN, LOW);
		delayMicroseconds(halfPeriodUs);
	}
}

void playTriumph() {
	playTone(392, 120);
	playTone(392, 120);
	playTone(392, 120);
	playTone(523, 400);
	playTone(0, 60);
	playTone(392, 120);
	playTone(523, 120);
	playTone(659, 120);
	playTone(784, 900);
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

void drawSmiley(bool happy) {
	display.clearDisplay();
	display.drawCircle(64, 32, 30, SSD1306_WHITE);
	display.fillCircle(50, 24, 4, SSD1306_WHITE);
	display.fillCircle(78, 24, 4, SSD1306_WHITE);
	for (int16_t dx = -18; dx < 18; dx++) {
		int16_t y1 = !happy ? 34 + (dx * dx) / 24 : 50 - (dx * dx) / 24;
		int16_t y2 = !happy ? 34 + ((dx + 1) * (dx + 1)) / 24 : 50 - ((dx + 1) * (dx + 1)) / 24;
		display.drawLine(64 + dx, y1, 64 + dx + 1, y2, SSD1306_WHITE);
		display.drawLine(64 + dx, y1 + 1, 64 + dx + 1, y2 + 1, SSD1306_WHITE);
	}
	display.display();
}

void sendRequest(const String& aktion, const String& geraet, const String& tokenId) {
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
	bool approved = response.indexOf("Zugang gestattet") >= 0;
	if (aktion == "Zugangsanfrage") {
		digitalWrite(LED_GREEN_PIN, approved ? HIGH : LOW);
		drawSmiley(approved);
		if (approved) {
			playTriumph();
		}
		else {
			playBaah();
		}
		accessDenied = !approved;
	}
	//responseHoldUntil = (aktion == "Zugangsanfrage" && !approved) ? 0 : millis() + 5000;
	shownSeconds = -1;
	Serial.println(title);
	Serial.println(response);
}

void updateTimer() {
	if (accessDenied || millis() < responseHoldUntil) return;
	long elapsed = (millis() - presentSince) / 1000;
	if (elapsed == shownSeconds) return;
	shownSeconds = elapsed;

	char buf[10];
	snprintf(buf, sizeof(buf), "%02ld:%02ld", elapsed / 60, elapsed % 60);
	display.clearDisplay();
	display.setTextSize(1);
	display.setTextColor(SSD1306_WHITE);
	display.setCursor(0, 0);
	display.println("Zeit auf's Geraet");
	display.setTextSize(3);
	display.setCursor(0, 22);
	display.print(buf);
	display.display();
}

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

	display.clearDisplay();
	for (uint8_t i = 0; i < RIPPLE_COUNT; i++) {
		if (!ripples[i].active) continue;
		display.drawCircle(ripples[i].x, ripples[i].y, ripples[i].radius, SSD1306_WHITE);
		ripples[i].radius += 2;
		if (ripples[i].radius > RIPPLE_MAX_RADIUS) ripples[i].active = false;
	}
	display.display();
}

void updateRedLed() {
	bool outOfService = digitalRead(OUT_OF_SERVICE_PIN) == HIGH;
	digitalWrite(LED_RED_PIN, (outOfService || accessDenied) ? HIGH : LOW);
}

bool outOfServiceShown = false;

void showOutOfService() {
	display.clearDisplay();
	for (int16_t offset = -3; offset <= 3; offset++) {
		display.drawLine(0, offset, OLED_WIDTH - 1, OLED_HEIGHT - 1 + offset, SSD1306_WHITE);
		display.drawLine(OLED_WIDTH - 1, offset, 0, OLED_HEIGHT - 1 + offset, SSD1306_WHITE);
	}
	display.display();
}

bool offlineServicesStarted = false;

void startOfflineServices() {
	if (offlineServicesStarted) return;
	loadMasterTokens();
	server.on("/api/MasterTokens", HTTP_POST, handleMasterTokens);
	server.begin();
	offlineServicesStarted = true;
}

void setup() {
	Serial.begin(115200);

	Wire.begin(OLED_SDA_PIN, OLED_SCL_PIN);
	if (!display.begin(SSD1306_SWITCHCAPVCC, OLED_ADDRESS)) {
		Serial.println("SSD1306 nicht gefunden");
		while (true) delay(1000);
	}

	pinMode(LED_GREEN_PIN, OUTPUT);
	digitalWrite(LED_GREEN_PIN, LOW);
	pinMode(BUZZER_PIN, OUTPUT);
	digitalWrite(BUZZER_PIN, LOW);
	pinMode(LED_RED_PIN, OUTPUT);
	digitalWrite(LED_RED_PIN, LOW);
	pinMode(OUT_OF_SERVICE_PIN, INPUT_PULLDOWN);
	SPI.begin();
	mfrc522.PCD_Init();

	if (connectWifi()) {
		startOfflineServices();
	}
	//showMessage("Bereit", "Karte auflegen");
}

void loop() {
	updateRedLed();
	if (WiFi.status() != WL_CONNECTED) {
		if (connectWifi()) {
			startOfflineServices();
		}
		//showMessage("Bereit", "Karte auflegen");
	}
	if (offlineServicesStarted) {
		server.handleClient();
	}

	if (digitalRead(OUT_OF_SERVICE_PIN) == HIGH) {
		digitalWrite(LED_GREEN_PIN, LOW);
		accessDenied = false;
		lastWasMaster = false;
		lastUid = "";
		if (!outOfServiceShown) {
			showOutOfService();
			outOfServiceShown = true;
		}
		delay(50);
		return;
	}
	outOfServiceShown = false;

	if (mfrc522.PICC_IsNewCardPresent() && mfrc522.PICC_ReadCardSerial()) {
		String uid = uidToHex(mfrc522.uid);
		lastCardSeen = millis();

		if (uid != lastUid) {
			lastUid = uid;
			presentSince = millis();
			lastWasMaster = isMasterToken(uid);
			if (lastWasMaster) {
				accessDenied = false;
				digitalWrite(LED_GREEN_PIN, HIGH);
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
			if (!accessDenied && !lastWasMaster) {
				sendRequest("Zugangsbeendigung", BuZ_DEVICE, lastUid);
			}
			digitalWrite(LED_GREEN_PIN, LOW);
			accessDenied = false;
			lastWasMaster = false;
			lastUid = "";
			//showMessage("Bereit", "Karte auflegen");
		}
	}

	if (lastUid.length() > 0) {
		updateTimer();
	}
	else if (!accessDenied && millis() >= responseHoldUntil) {
		showRipples();
	}
	delay(50);
}
