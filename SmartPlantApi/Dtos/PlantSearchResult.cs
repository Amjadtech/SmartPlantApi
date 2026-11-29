
namespace SmartPlantApi.Dtos
{
    public class PlantSearchResult
    {
        // Plantens ID fra det eksterne API
        public int Id { get; set; }

        // Plantens almindelige navn
        public string? CommonName { get; set; }

        // Plantens videnskabelige navn
        public string ScientificName { get; set; } = string.Empty;

        // Link til et billede af planten
        public string? ImageUrl { get; set; }
    }
}
