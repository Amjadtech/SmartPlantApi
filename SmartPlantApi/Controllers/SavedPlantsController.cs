
using Microsoft.AspNetCore.Mvc;
using SmartPlantApi.Models;
using SmartPlantApi.Repositories;

namespace SmartPlantApi.Controllers
{
    [ApiController]
    [Route("api/savedplants")]
    public class SavedPlantsController : ControllerBase
    {
        private readonly IPlantRepository _repository;

        public SavedPlantsController(IPlantRepository repository)
        {
            _repository = repository;
        }


        // US10: Henter alle planter, som er gemt i databasen.
        [HttpGet]
        public async Task<ActionResult<List<Plant>>> GetAll()
        {
            // Henter planterne gennem vores repository.
            var plants = await _repository.GetAllAsync();

            // Returnerer plantelisten til hjemmesiden.
            return Ok(plants);
        }


        // US10: Gemmer en ny plante i databasen.
        [HttpPost]
        public async Task<ActionResult<Plant>> AddPlant(
            [FromBody] Plant plant)
        {
            // Plantens navn er obligatorisk.
            if (string.IsNullOrWhiteSpace(plant.Name))
            {
                return BadRequest("Plantens navn skal udfyldes.");
            }


            // US10: Jordfugtighed og lysbehov er obligatoriske.
            if (plant.MinSoilMoisture == null ||
                plant.MaxSoilMoisture == null ||
                plant.MinLightLux == null ||
                plant.MaxLightLux == null)
            {
                return BadRequest(
                    "Plantens vandings- og lysbehov skal være udfyldt.");
            }


            // Gemmer planten gennem vores repository.
            var savedPlant = await _repository.AddAsync(plant);

            // Returnerer den gemte plante med dens ID.
            return Ok(savedPlant);
        }


    }
}
