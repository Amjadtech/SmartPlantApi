using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using SmartPlantApi.Dtos;
using SmartPlantApi.Models;
using SmartPlantApi.Repositories;

namespace SmartPlantApi.Controllers;

/// <summary>US04: Gemmer og henter sensorernes målinger.</summary>
[Route("api/[controller]")]
[ApiController]
public class SensorMeasurementsController : ControllerBase
{
    private readonly ISensorMeasurementRepository _repository;
    private readonly ILogger<SensorMeasurementsController> _logger;

    public SensorMeasurementsController(
        ISensorMeasurementRepository repository,
        ILogger<SensorMeasurementsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // POST api/SensorMeasurements
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] SensorDataRequest request)
    {
        if (double.IsNaN(request.SoilMoisturePercent) ||
            double.IsInfinity(request.SoilMoisturePercent) ||
            request.SoilMoisturePercent < 0 || request.SoilMoisturePercent > 100)
        {
            return BadRequest("Jordfugtighed skal være mellem 0 og 100.");
        }

        if (double.IsNaN(request.LightLevelLux) ||
            double.IsInfinity(request.LightLevelLux) || request.LightLevelLux < 0)
        {
            return BadRequest("Lysniveau skal være et gyldigt tal og må ikke være negativt.");
        }

        if (request.RecordedAt == default)
        {
            return BadRequest("Tidspunktet for målingen er ugyldigt.");
        }

        var recordedAt = request.RecordedAt.UtcDateTime;
        var measurements = new List<SensorMeasurement>
        {
            new() { SensorType = "SoilMoisture", Value = request.SoilMoisturePercent, RecordedAt = recordedAt },
            new() { SensorType = "LightLevel", Value = request.LightLevelLux, RecordedAt = recordedAt }
        };

        try
        {
            await _repository.SaveMeasurementsAsync(measurements);
            return Ok(new { message = "Målingerne er gemt i databasen.", count = measurements.Count });
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Kunne ikke gemme sensormålinger i MySQL.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Databasefejl. Målingerne kunne ikke gemmes.");
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(exception, "Databaseforbindelsen kunne ikke åbnes.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Databasefejl. Målingerne kunne ikke gemmes.");
        }
    }

    // GET api/SensorMeasurements
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var measurements = await _repository.GetAllMeasurementsAsync();
            return Ok(measurements);
        }
        catch (MySqlException exception)
        {
            _logger.LogError(exception, "Kunne ikke hente sensormålinger fra MySQL.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Databasefejl. Målingerne kunne ikke hentes.");
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(exception, "Databaseforbindelsen kunne ikke åbnes.");
            return StatusCode(StatusCodes.Status500InternalServerError,
                "Databasefejl. Målingerne kunne ikke hentes.");
        }
    }
}
