CREATE DATABASE IF NOT EXISTS smartplant;
USE smartplant;

CREATE TABLE IF NOT EXISTS SensorMeasurements
(
    Id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    SensorType VARCHAR(50) NOT NULL,
    Value DOUBLE NOT NULL,
    RecordedAt DATETIME NOT NULL
);

-- Kontrol: viser de gemte målinger
SELECT * FROM SensorMeasurements ORDER BY RecordedAt DESC;
