
using System.Text.Json;
using SmartPlantApi.Dtos;

namespace SmartPlantApi.Services
{
    public class PlantSearchService
    {
        private readonly HttpClient _httpClient;

        // HttpClient bruges til at kontakte det eksterne API
        public PlantSearchService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Søger efter planter ud fra et navn
        public async Task<List<PlantSearchResult>> SearchPlantsAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new List<PlantSearchResult>();
            }

            // iNaturalist API. Taxon 47126 betyder planter
            string url = "https://api.inaturalist.org/v1/taxa/autocomplete"
                + "?q=" + Uri.EscapeDataString(name.Trim())
                + "&taxon_id=47126";

            // Sender en GET-request til API'et
            using var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            // Læser svaret som JSON
            string json = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(json);

            var plants = new List<PlantSearchResult>();

            // Gennemgår alle planter i søgeresultatet
            foreach (var item in document.RootElement.GetProperty("results").EnumerateArray())
            {
                string? commonName = null;
                string? imageUrl = null;

                if (item.TryGetProperty("preferred_common_name", out var common))
                {
                    commonName = common.GetString();
                }

                if (item.TryGetProperty("default_photo", out var photo)
                    && photo.ValueKind == JsonValueKind.Object
                    && photo.TryGetProperty("medium_url", out var image))
                {
                    imageUrl = image.GetString();
                }

                plants.Add(new PlantSearchResult
                {
                    Id = item.GetProperty("id").GetInt32(),
                    CommonName = commonName,
                    ScientificName = item.GetProperty("name").GetString() ?? "",
                    ImageUrl = imageUrl
                });
            }

            return plants;
        }
    }
}

