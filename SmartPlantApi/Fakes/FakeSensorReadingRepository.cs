using SmartPlantApi.Models;
using SmartPlantApi.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace SmartPlant.UnitTests.Fakes
{
    public class FakeSensorReadingRepository : ISensorReadingRepository
    {
        private readonly List<SensorReading> _readings = new();

        public void Add(SensorReading reading)
        {
            _readings.Add(reading);
        }

        public SensorReading? GetLatest()
        {
            return _readings
                .OrderByDescending(r => r.RecordedAt)
                .FirstOrDefault();
        }
    }
}