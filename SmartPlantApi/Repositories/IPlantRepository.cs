
using SmartPlantApi.Models;

namespace SmartPlantApi.Repositories;

// Et interface, der beskriver, hvad vi skal kunne gøre med planter.
public interface IPlantRepository
{
    // Gemmer en ny plante i databasen.
    // Returnerer planten med dens ID.
    Task<Plant> AddAsync(Plant plant);

    // Henter alle gemte planter fra databasen.
    Task<List<Plant>> GetAllAsync();
}

