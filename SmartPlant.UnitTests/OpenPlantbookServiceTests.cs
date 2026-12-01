
using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using SmartPlantApi.Services;
using Xunit;

namespace SmartPlant.UnitTests
{
    public class OpenPlantbookServiceTests
    {
        // Test 1: Kontrollerer at vi kan hente plejebehov
        [Fact]
        public async Task GetPlantDetails_ReturnsCareInformation()
        {
            var settings = new Dictionary<string, string?>
            {
                { "OpenPlantbook:ApiKey", "test-key" }
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            // Falske planteoplysninger fra API'et
            string json = """
                {
                    "pid": "monstera deliciosa",
                    "min_soil_moist": 15,
                    "max_soil_moist": 60,
                    "min_light_lux": 800,
                    "max_light_lux": 15000,
                    "min_temp": 12,
                    "max_temp": 32
                }
                """;

            var handler = new FakeHttpHandler(json);
            using var httpClient = new HttpClient(handler);

            var service = new OpenPlantbookService(
                httpClient, configuration);

            var result = await service.GetPlantDetailsAsync(
                "Monstera deliciosa");

            Assert.NotNull(result);

            var plant = result.Value;

            Assert.Equal("monstera deliciosa",
                plant.GetProperty("pid").GetString());

            Assert.Equal(15,
                plant.GetProperty("min_soil_moist").GetInt32());

            Assert.Equal(60,
                plant.GetProperty("max_soil_moist").GetInt32());

            Assert.Equal(800,
                plant.GetProperty("min_light_lux").GetInt32());
        }

        // Test 2: Kontrollerer at API-nøglen er nødvendig
        [Fact]
        public async Task GetPlantDetails_MissingApiKey_ThrowsException()
        {
            var configuration = new ConfigurationBuilder().Build();

            using var httpClient = new HttpClient();

            var service = new OpenPlantbookService(
                httpClient, configuration);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.GetPlantDetailsAsync("Monstera deliciosa")
            );
        }

        // Test 3: Kontrollerer fejl fra Open Plantbook
        [Fact]
        public async Task GetPlantDetails_ApiError_ThrowsHttpRequestException()
        {
            var settings = new Dictionary<string, string?>
            {
                { "OpenPlantbook:ApiKey", "test-key" }
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            // Simulerer HTTP 503 - Service Unavailable
            var handler = new ApiErrorHandler();
            using var httpClient = new HttpClient(handler);

            var service = new OpenPlantbookService(
                httpClient, configuration);

            await Assert.ThrowsAsync<HttpRequestException>(
                () => service.GetPlantDetailsAsync("Monstera deliciosa")
            );
        }

        // Falsk HTTP-forbindelse med planteoplysninger
        private class FakeHttpHandler : HttpMessageHandler
        {
            private readonly string _json;

            public FakeHttpHandler(string json)
            {
                _json = json;
            }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        _json, Encoding.UTF8, "application/json")
                };

                return Task.FromResult(response);
            }
        }

        // Falsk HTTP-forbindelse, der returnerer fejl
        private class ApiErrorHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                return Task.FromResult(
                    new HttpResponseMessage(
                        HttpStatusCode.ServiceUnavailable)
                );
            }
        }
    }
}
