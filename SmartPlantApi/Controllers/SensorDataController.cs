using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartPlantApi.Dtos;
using SmartPlantApi.Repositories;

namespace SmartPlantApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SensorDataController : ControllerBase
    {
        private readonly ISensorReadingRepository? _repository;

        public SensorDataController(
            ISensorReadingRepository? repository = null)
        {
            _repository = repository;
        }

        [HttpPost]
        public IActionResult Post([FromBody] SensorDataRequest request)
        {
            if (double.IsNaN(request.SoilMoisturePercent) ||
                double.IsInfinity(request.SoilMoisturePercent) ||
                request.SoilMoisturePercent < 0 ||
                request.SoilMoisturePercent > 100)
            {
                return BadRequest("Jordfugtighed skal være mellem 0 og 100.");
            }
            if (double.IsNaN(request.LightLevelLux) ||
                 double.IsInfinity(request.LightLevelLux) ||
                  request.LightLevelLux < 0)
            {
                return BadRequest("Lysniveau skal være et gyldigt tal og må ikke være negativt.");
            }
            if (request.RecordedAt == default)
            {
                return BadRequest("Tidspunktet for målingen er ugyldigt.");
            }

            return Ok(request);
        }

        [HttpGet("latest")]
        public IActionResult GetLatest()
        {
            var reading = _repository?.GetLatest();

            if (reading == null)
            {
                return NotFound();
            }

            return Ok(reading);
        }

    }
}
