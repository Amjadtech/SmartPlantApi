
using Microsoft.EntityFrameworkCore;
using SmartPlantApi.Data;
using SmartPlantApi.Models;

namespace SmartPlantApi.Repositories;

// Klassen bruger Entity Framework til at gemme og hente planter.
public class PlantRepository : IPlantRepository
{
    // Giver adgang til databasen gennem EF Core.
    private readonly SmartPlantDbContext _context;

    // Constructor: modtager vores databasecontext.
    public PlantRepository(SmartPlantDbContext context)
    {
        _context = context;
    }

    // Gemmer en ny plante i databasen.
    public async Task<Plant> AddAsync(Plant plant)
    {
        // Fortæller EF Core, at planten skal tilføjes.
        _context.Plants.Add(plant);

        // Gemmer ændringerne i databasen.
        await _context.SaveChangesAsync();

        // Returnerer planten med dens nye ID.
        return plant;
    }

    // Henter alle gemte planter fra databasen.
    public async Task<List<Plant>> GetAllAsync()
    {
        // Henter planterne uden at spore ændringer.
        return await _context.Plants
            .AsNoTracking()
            .OrderByDescending(p => p.Id)
            .ToListAsync();
    }
}
