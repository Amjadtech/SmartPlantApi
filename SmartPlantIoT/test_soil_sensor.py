import unittest
from soil_sensor import SoilSensor


class SoilSensorTests(unittest.TestCase):

    def setUp(self):
        self.sensor = SoilSensor()

    def test_valid_moisture(self):
        # Arrange
        moisture = 35.5

        # Act
        result = self.sensor.validate(moisture)

        # Assert
        self.assertTrue(result)

    def test_minimum_moisture(self):
        self.assertTrue(self.sensor.validate(0))

    def test_maximum_moisture(self):
        self.assertTrue(self.sensor.validate(100))

    def test_negative_moisture(self):
        with self.assertRaises(ValueError):
            self.sensor.validate(-10)

    def test_moisture_above_100(self):
        with self.assertRaises(ValueError):
            self.sensor.validate(120)

    def test_nan_moisture(self):
        with self.assertRaises(ValueError):
            self.sensor.validate(float("nan"))

    def test_infinite_moisture(self):
        with self.assertRaises(ValueError):
            self.sensor.validate(float("inf"))

    def test_negative_infinite_moisture(self):
        with self.assertRaises(ValueError):
            self.sensor.validate(float("-inf"))

    def test_read_moisture_returns_valid_value(self):
        moisture = self.sensor.read_moisture()

        self.assertIsInstance(moisture, (int, float))
        self.assertGreaterEqual(moisture, 0)
        self.assertLessEqual(moisture, 100)

    def test_get_reading_contains_moisture_and_timestamp(self):
        reading = self.sensor.get_reading()

        self.assertIn("soilMoisturePercent", reading)
        self.assertIn("recordedAt", reading)


if __name__ == "__main__":
    unittest.main()