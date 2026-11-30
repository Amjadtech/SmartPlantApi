
using Microsoft.AspNetCore.Mvc;
using SmartPlantApi.Services;

namespace SmartPlantApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlantCareController : ControllerBase
    {
        private readonly OpenPlantbookService _plantbookService;

        public PlantCareController(OpenPlantbookService plantbookService)
        {
            _plantbookService = plantbookService;
        }

        // GET: api/plantcare?name=Monstera%20deliciosa
        [HttpGet]
        public async Task<IActionResult> GetCare(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Du skal angive et plantenavn.");
            }

            try
            {
                var plant = await _plantbookService.GetPlantDetailsAsync(name);

                if (plant == null)
                {
                    return NotFound("Ingen plejebehov fundet.");
                }

                return Ok(plant);
            }
            catch (HttpRequestException ex)
            {
                // Planten blev ikke fundet i API'et
                if (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound(
                        "Der findes ikke tilgængelige plejebehov for denne plante.");
                }

                // Andre fejl fra Open Plantbook
                return StatusCode(502,
                    "Kunne ikke hente plejebehov fra Open Plantbook.");
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504,
                    "Det tog for lang tid at hente plejebehov.");
            }
        }
    }
}

