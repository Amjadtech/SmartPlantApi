using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartPlantApi.Dtos;
using SmartPlantApi.Models;

namespace SmartPlantApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SensorDataController : ControllerBase
    {
        private readonly SensorConnection _sensorConnection;

        public SensorDataController(SensorConnection sensorConnection)
        {
            _sensorConnection = sensorConnection;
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

            // Registrerer tidspunktet for senest modtagne sensordata
            _sensorConnection.LastReceivedAt = DateTime.UtcNow;

            return Ok(request);
        }

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            bool isConnected = _sensorConnection.IsConnected(DateTime.UtcNow);

            return Ok(new { isConnected });
        }
    }
}