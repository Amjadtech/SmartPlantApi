using SmartPlantApi.Models;

namespace SmartPlantApi.Repositories;

public interface ISensorMeasurementRepository
{
    Task SaveMeasurementsAsync(IReadOnlyCollection<SensorMeasurement> measurements);
    Task<List<SensorMeasurement>> GetAllMeasurementsAsync();
}
