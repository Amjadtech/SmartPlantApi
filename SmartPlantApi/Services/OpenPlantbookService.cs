
using System.Net.Http.Headers;
using System.Text.Json;

namespace SmartPlantApi.Services
{
    public class OpenPlantbookService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public OpenPlantbookService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        // Henter plejebehov ud fra plantens videnskabelige navn
        public async Task<JsonElement?> GetPlantDetailsAsync(
            string scientificName)
        {
            // Henter den hemmelige token fra User Secrets
            string? apiKey =
                _configuration["OpenPlantbook:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException(
                    "Open Plantbook API-nøglen mangler.");

            // Laver adressen til Open Plantbook
            string url =
                "https://open.plantbook.io/api/v1/plant/detail/"
                + Uri.EscapeDataString(scientificName.Trim().ToLowerInvariant())
                + "/";

            using var request =
                new HttpRequestMessage(HttpMethod.Get, url);

            // Sender API-nøglen med forespørgslen
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Token", apiKey);

            using var response =
                await _httpClient.SendAsync(request);

            // Kontrollerer at API-kaldet lykkedes
            response.EnsureSuccessStatusCode();

            // Læser svaret fra Open Plantbook
            string json =
                await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(json);

            return document.RootElement.Clone();
        }
    }
}
