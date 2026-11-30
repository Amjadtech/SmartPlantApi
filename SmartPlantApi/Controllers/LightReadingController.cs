
using Microsoft.AspNetCore.Mvc;
using SmartPlantApi.Dtos;
using SmartPlantApi.Services;

namespace SmartPlantApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LightReadingController : ControllerBase
    {
        [HttpGet("latest")]
        public IActionResult GetLatest()
        {
            var service = new LightLevelService();

            var reading = new LatestLightReadingResponse
            {
                LightLevelLux = 650,
                RecordedAt = DateTimeOffset.UtcNow,
                Status = service.GetStatus(650, 400, 800)
            };

            return Ok(reading);
        }
    }
}



