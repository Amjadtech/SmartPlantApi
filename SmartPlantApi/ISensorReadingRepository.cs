using SmartPlantApi.Models;

namespace SmartPlantApi.Repositories
{
    public interface ISensorReadingRepository
    {
        SensorReading? GetLatest();
    }
}