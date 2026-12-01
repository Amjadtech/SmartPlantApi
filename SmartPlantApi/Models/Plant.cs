using System.ComponentModel.DataAnnotations;

namespace SmartPlantApi.Models;

// Denne klasse beskriver en plante og dens behov.
public class Plant
{
    // Plantens unikke ID i databasen.
    public int Id { get; set; }


    // Plantens navn er obligatorisk.
    [Required(ErrorMessage = "Plantens navn skal udfyldes.")]
    public string Name { get; set; } = string.Empty;

    // Den mindste anbefalede jordfugtighed i procent.
    public double? MinSoilMoisture { get; set; }

    // Den højeste anbefalede jordfugtighed i procent.
    public double? MaxSoilMoisture { get; set; }

    // Den mindste anbefalede lysmængde i lux.
    public double? MinLightLux { get; set; }

    // Den højeste anbefalede lysmængde i lux.
    public double? MaxLightLux { get; set; }
}

