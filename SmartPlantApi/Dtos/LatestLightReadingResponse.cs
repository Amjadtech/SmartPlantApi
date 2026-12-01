namespace SmartPlantApi.Dtos
{
    public class LatestLightReadingResponse
    {
        // lysniveau i lux
        public double LightLevelLux { get; set; }

        // tidspunkt for registrering
        public DateTimeOffset RecordedAt { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
