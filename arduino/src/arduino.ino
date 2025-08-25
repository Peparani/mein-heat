#include <ArduinoJson.h>
#include <ArduinoMqttClient.h>
#include <WiFiNINA.h>
#include <Wire.h>
#include "Adafruit_ADT7410.h"
#include <NTPClient.h>
#include <WiFiUdp.h>
#include "arduino_secrets.h"

Adafruit_ADT7410 tempsensor = Adafruit_ADT7410();
char ssid[] = SECRET_SSID;
char pass[] = SECRET_PASS;
WiFiUDP ntpUDP;
NTPClient timeClient(ntpUDP);

void setupNTP(){
  timeClient.begin();
};

unsigned long getTime(){
  timeClient.update();
  return timeClient.getEpochTime();
}

WiFiClient wifiClient;
MqttClient mqttClient(wifiClient);

const char MQTT_USER[] = SECRET_MQTT_USER;
const char MQTT_PASS[] = SECRET_MQTT_PASS;
const char broker[] = SECRET_BROKER;
int        port     = 1883;

const String temp_topic = String(SECRET_TOPIC) + String(SECRET_ARDUINO_ID);
const char* topic = temp_topic.c_str();

const long interval = 5000;
unsigned long previousMillis = 0;

int sequence = 0;
unsigned long startTime = 0;
JsonDocument message;
unsigned long currentMillis; 
float c;
unsigned long unixTimestamp;
int wifiStatus;
bool mqttStatus;
const String ArduinoID = String("ID") + SECRET_ARDUINO_ID;

void connectToWiFiLoop() {
  while (WiFi.begin(ssid, pass) != WL_CONNECTED) {
    delay(5000);
  }
}

void connectToMqttBroker() {
  while (!mqttClient.connect(broker, port)) {
    delay(5000);
  }
}

void connectWiFiAndBroker() {
  wifiStatus = WiFi.status();
  mqttStatus = mqttClient.connected();

  while ( wifiStatus == WL_DISCONNECTED || wifiStatus == WL_CONNECTION_LOST || !mqttStatus ) {
    if ( wifiStatus == WL_DISCONNECTED || wifiStatus == WL_CONNECTION_LOST ) {
      WiFi.begin(ssid, pass);
    } else if (!mqttStatus) {
      mqttClient.connect(broker, port);
    }
    wifiStatus = WiFi.status();
    mqttStatus = mqttClient.connected();
  }
}

void setup() {

  setupNTP();
  Serial.begin(9600);
  
  while (!tempsensor.begin()) {
    delay(100);
  }
  delay(250); // sensor takes 250 ms to get first readings
  tempsensor.setResolution(ADT7410_16BIT);
  
  connectToWiFiLoop(); 

  // You can provide a unique client ID, if not set the library uses Arduino-millis()
  // Each client must have a unique client ID
  mqttClient.setId(ArduinoID);
  mqttClient.setUsernamePassword(MQTT_USER,MQTT_PASS);
  connectWiFiAndBroker(); 
  
  currentMillis = millis();
  c = tempsensor.readTempC();
  unixTimestamp = getTime();
  startTime = getTime();
  message["timestamp"] = 0;
  message["value"][0] = 0;
  message["sequence"] = sequence;
  message["meta"]["startup"] = startTime;
}

void loop() {
  mqttClient.poll(); // keep broker connection
  currentMillis = millis();
  
  wifiStatus = WiFi.status();
  mqttStatus = mqttClient.connected();

  if ( mqttStatus == WL_DISCONNECTED || wifiStatus == WL_CONNECTION_LOST || !mqttStatus) {
    connectWiFiAndBroker();
  }
  
  // delay(1000);
  if (currentMillis - previousMillis >= interval) {
    previousMillis = currentMillis;
    mqttClient.beginMessage(topic);

    unixTimestamp = getTime();
    
    message["timestamp"] = unixTimestamp;
    message["value"][0] = tempsensor.readTempC();
    message["sequence"] = sequence;
    serializeJson(message,mqttClient);
    message["timestamp"] = 0;
    message["value"][0] = 0;
    message["sequence"] = 0;

    mqttClient.endMessage();
    sequence++;
  }
}
