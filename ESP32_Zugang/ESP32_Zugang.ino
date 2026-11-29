#include <WiFi.h>
#include <HTTPClient.h>
#include <SPI.h>
#include <MFRC522.h>
#include <Wire.h>
#include <Adafruit_GFX.h>
#include <Adafruit_SSD1306.h>

const char WIFI_SSID[] = "FRITZ!Box 6591 Cable YC"; // Private
//const char WIFI_SSID[] = "NuF_Team";
//const char WIFI_SSID[] = "NuF_Nutzer*innen";
const char WIFI_PASSWORD[] = "01375639853553665919"; // Private
//const char WIFI_PASSWORD[] = "74684900175801874942";
//const char WIFI_PASSWORD[] = "offene_Werkstatt";
const char HOST_URL[] = "http://192.168.178.84:5080/api/parse"; // Private
//const char HOST_URL[] = "http://192.168.178.78:5080/api/parse";
const char BuZ_DEVICE[] = "Bandsäge";

const uint8_t RC522_SS_PIN = 5;
const uint8_t RC522_RST_PIN = 27;
const uint8_t OLED_SDA_PIN = 21;
const uint8_t OLED_SCL_PIN = 22;
const uint8_t LED_GREEN_PIN = 2;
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
	WiFi.begin(WIFI_SSID, WIFI_PASSWORD);
	unsigned long start = millis();
	while (WiFi.status() != WL_CONNECTED && millis() - start < 15000) {
		delay(250);
	}
	if (WiFi.status() == WL_CONNECTED) {
		showMessage("WLAN", "Verbunden: " + WiFi.localIP().toString());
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
		accessDenied = !approved;
	}
	else {
		//showMessage(title, response);
	}
	responseHoldUntil = (aktion == "Zugangsanfrage" && !approved) ? 0 : millis() + 5000;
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
	display.println("Zeit auf Leser");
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

void setup() {
	Serial.begin(115200);

	Wire.begin(OLED_SDA_PIN, OLED_SCL_PIN);
	if (!display.begin(SSD1306_SWITCHCAPVCC, OLED_ADDRESS)) {
		Serial.println("SSD1306 nicht gefunden");
		while (true) delay(1000);
	}

	pinMode(LED_GREEN_PIN, OUTPUT);
	digitalWrite(LED_GREEN_PIN, LOW);
	SPI.begin();
	mfrc522.PCD_Init();

	connectWifi();
	//showMessage("Bereit", "Karte auflegen");
}

void loop() {
	if (WiFi.status() != WL_CONNECTED) {
		connectWifi();
		//showMessage("Bereit", "Karte auflegen");
	}

	if (mfrc522.PICC_IsNewCardPresent() && mfrc522.PICC_ReadCardSerial()) {
		String uid = uidToHex(mfrc522.uid);
		lastCardSeen = millis();

		if (uid != lastUid) {
			lastUid = uid;
			presentSince = millis();
			sendRequest("Zugangsanfrage", BuZ_DEVICE, uid);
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
			sendRequest("Zugangsbeendigung", BuZ_DEVICE, lastUid);
			digitalWrite(LED_GREEN_PIN, LOW);
			accessDenied = false;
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
