
using Microsoft.AspNetCore.Mvc;
using SmartPlantApi.Services;

namespace SmartPlantApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlantsController : ControllerBase
    {
        private readonly PlantSearchService _plantSearchService;

        // Constructor: Modtager vores søgeservice
        public PlantsController(PlantSearchService plantSearchService)
        {
            _plantSearchService = plantSearchService;
        }

        // GET: api/plants/search?name=Monstera
        [HttpGet("search")]
        public async Task<IActionResult> Search(string? name)
        {
            // Kontrollerer, at brugeren har skrevet et navn
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Du skal skrive et plantenavn.");
            }

            try
            {
                // Søger efter planten gennem vores service
                var plants = await _plantSearchService.SearchPlantsAsync(name);

                // Returnerer resultaterne til brugeren
                return Ok(plants);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "Kunne ikke hente planter fra det eksterne API.");
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, "Plantesøgningen tog for lang tid.");
            }
            catch (System.Text.Json.JsonException)
            {
                return StatusCode(502, "Det eksterne API sendte et ugyldigt svar.");
            }
        }
    }
}



