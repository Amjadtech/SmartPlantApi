namespace SmartPlantApi.Models;

/// <summary>En enkelt måling fra en sensor.</summary>
public class SensorMeasurement
{
    public int Id { get; set; }
    public string SensorType { get; set; } = string.Empty;
    public double Value { get; set; }
    public DateTime RecordedAt { get; set; }
}
