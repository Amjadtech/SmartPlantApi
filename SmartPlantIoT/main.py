import time
from soil_sensor import SoilSensor

MEASUREMENT_INTERVAL = 5


def main():
    sensor = SoilSensor()

    print("SmartPlant - Jordfugtighedsmåling startet")
    print("Tilstand: Simuleret sensor")

    while True:
        try:
            reading = sensor.get_reading()

            print(
                f"Jordfugtighed: "
                f"{reading['soilMoisturePercent']} % | "
                f"Tidspunkt: {reading['recordedAt']}"
            )

        except (ValueError, OSError, TypeError) as error:
            print(f"Sensorfejl: {error}")

        time.sleep(MEASUREMENT_INTERVAL)


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        print("\nSmartPlant er stoppet.")