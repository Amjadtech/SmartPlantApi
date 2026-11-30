using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using SmartPlantApi.Controllers;
using SmartPlantApi.Dtos;
using SmartPlantApi.Models;
using SmartPlantApi.Repositories;

namespace SmartPlant.UnitTests;

public class SensorMeasurementsControllerTests
{
    [Fact]
    public async Task Post_ValidRequest_SavesTwoMeasurementsAndReturnsOk()
    {
        var repository = new FakeSensorMeasurementRepository();
        var controller = new SensorMeasurementsController(repository, NullLogger<SensorMeasurementsController>.Instance);
        var request = new SensorDataRequest
        {
            SoilMoisturePercent = 45,
            LightLevelLux = 600,
            RecordedAt = DateTimeOffset.UtcNow
        };

        var result = await controller.Post(request);

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(2, repository.Saved.Count);
        Assert.Contains(repository.Saved, x => x.SensorType == "SoilMoisture" && x.Value == 45);
        Assert.Contains(repository.Saved, x => x.SensorType == "LightLevel" && x.Value == 600);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task Post_InvalidMoisture_ReturnsBadRequest(double moisture)
    {
        var repository = new FakeSensorMeasurementRepository();
        var controller = new SensorMeasurementsController(repository, NullLogger<SensorMeasurementsController>.Instance);
        var request = new SensorDataRequest
        {
            SoilMoisturePercent = moisture,
            LightLevelLux = 600,
            RecordedAt = DateTimeOffset.UtcNow
        };

        var result = await controller.Post(request);

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Empty(repository.Saved);
    }

    [Fact]
    public async Task Get_ReturnsMeasurementsFromRepository()
    {
        var repository = new FakeSensorMeasurementRepository();
        repository.Results.Add(new SensorMeasurement
        {
            Id = 1, SensorType = "SoilMoisture", Value = 45, RecordedAt = DateTime.UtcNow
        });
        var controller = new SensorMeasurementsController(repository, NullLogger<SensorMeasurementsController>.Instance);

        var result = await controller.Get();

        var ok = Assert.IsType<OkObjectResult>(result);
        var data = Assert.IsAssignableFrom<List<SensorMeasurement>>(ok.Value);
        Assert.Single(data);
    }

    private sealed class FakeSensorMeasurementRepository : ISensorMeasurementRepository
    {
        public Exception? SaveException { get; set; }
        public Exception? GetException { get; set; }
        public List<SensorMeasurement> Saved { get; } = [];
        public List<SensorMeasurement> Results { get; } = [];

        public Task SaveMeasurementsAsync(IReadOnlyCollection<SensorMeasurement> measurements)
        {
            if (SaveException != null)
                return Task.FromException(SaveException);

            Saved.AddRange(measurements);
            return Task.CompletedTask;
        }

        public Task<List<SensorMeasurement>> GetAllMeasurementsAsync()
        {
            if (GetException != null)
                return Task.FromException<List<SensorMeasurement>>(GetException);

            return Task.FromResult(Results);
        }
    }
}
