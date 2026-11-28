import unittest
from unittest.mock import patch
from main import main


class MainTests(unittest.TestCase):

    @patch("main.time.sleep")
    @patch("main.SoilSensor")
    @patch("builtins.print")
    def test_program_continues_after_sensor_error(
        self, mock_print, mock_sensor, mock_sleep
    ):
        # Arrange
        sensor = mock_sensor.return_value

        sensor.get_reading.side_effect = [
            ValueError("Ugyldig måling"),
            {
                "soilMoisturePercent": 45.5,
                "recordedAt": "2026-11-28T18:00:00+00:00"
            },
            KeyboardInterrupt()
        ]

        # Act
        with self.assertRaises(KeyboardInterrupt):
            main()

        # Assert
        mock_print.assert_any_call(
            "Sensorfejl: Ugyldig måling"
        )

        mock_print.assert_any_call(
            "Jordfugtighed: 45.5 % | "
            "Tidspunkt: 2026-11-28T18:00:00+00:00"
        )

        self.assertEqual(sensor.get_reading.call_count, 3)
        self.assertEqual(mock_sleep.call_count, 2)

    @patch("main.time.sleep")
    @patch("main.SoilSensor")
    def test_measurement_interval(
        self, mock_sensor, mock_sleep
    ):
        # Arrange
        sensor = mock_sensor.return_value

        sensor.get_reading.return_value = {
            "soilMoisturePercent": 50,
            "recordedAt": "2026-11-28T18:00:00+00:00"
        }

        mock_sleep.side_effect = KeyboardInterrupt()

        # Act
        with self.assertRaises(KeyboardInterrupt):
            main()

        # Assert
        mock_sleep.assert_called_once_with(5)


if __name__ == "__main__":
    unittest.main()