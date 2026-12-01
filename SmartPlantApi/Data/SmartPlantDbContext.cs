
using Microsoft.EntityFrameworkCore;
using SmartPlantApi.Models;

namespace SmartPlantApi.Data;

// Denne klasse forbinder vores Plant-model med Entity Framework.
public class SmartPlantDbContext : DbContext
{
    // Constructor: modtager databaseindstillingerne.
    public SmartPlantDbContext(
        DbContextOptions<SmartPlantDbContext> options)
        : base(options)
    {
    }

    // Repræsenterer Plants-tabellen i databasen.
    public DbSet<Plant> Plants { get; set; }
        = null!;
}

