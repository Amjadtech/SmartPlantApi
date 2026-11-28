import random
import math
from datetime import datetime, timezone


class SoilSensor:

    def read_moisture(self):
        # Simuleret jordfugtighed mellem 0 og 100 %
        return round(random.uniform(0, 100), 2)

    

    def validate(self, moisture):
        # Kontrollér om målingen er gyldig
        if not math.isfinite(moisture):
            raise ValueError("Ugyldig fugtighedsmåling")

        if not 0 <= moisture <= 100:
            raise ValueError(
                "Jordfugtigheden skal være mellem 0 og 100 %"
            )

        return True

    def get_reading(self):
        moisture = self.read_moisture()

        self.validate(moisture)

        return {
            "soilMoisturePercent": moisture,
            "recordedAt": datetime.now(timezone.utc).isoformat()
        }