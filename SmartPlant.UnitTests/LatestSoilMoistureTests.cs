using Microsoft.AspNetCore.Mvc;
using SmartPlantApi.Controllers;
using SmartPlantApi.Models;
using SmartPlant.UnitTests.Fakes;
using Xunit;

namespace SmartPlant.UnitTests
{
    public class LatestSoilMoistureTests
    {
        [Fact]
        public void GetLatest_NoMeasurements_ReturnsNotFound()
        {
            // Arrange
            var repository = new FakeSensorReadingRepository();
            var controller = new SensorDataController(repository);

            // Act
            var result = controller.GetLatest();

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void GetLatest_ExistingMeasurement_ReturnsOk()
        {
            // Arrange
            var repository = new FakeSensorReadingRepository();

            repository.Add(new SensorReading
            {
                Id = 1,
                SoilMoisturePercent = 45,
                RecordedAt = DateTime.UtcNow
            });

            var controller = new SensorDataController(repository);

            // Act
            var result = controller.GetLatest();

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public void GetLatest_MultipleMeasurements_ReturnsLatestMeasurement()
        {
            // Arrange
            var repository = new FakeSensorReadingRepository();

            var latestTime = new DateTime(2026, 11, 30, 10, 0, 0);

            repository.Add(new SensorReading
            {
                Id = 2,
                SoilMoisturePercent = 65,
                RecordedAt = latestTime
            });

            repository.Add(new SensorReading
            {
                Id = 1,
                SoilMoisturePercent = 30,
                RecordedAt = latestTime.AddHours(-1)
            });

            var controller = new SensorDataController(repository);

            // Act
            var result = controller.GetLatest();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var reading = Assert.IsType<SensorReading>(okResult.Value);

            Assert.Equal(2, reading.Id);
            Assert.Equal(65.0, reading.SoilMoisturePercent);
            Assert.Equal(latestTime, reading.RecordedAt);
        }
    }
}