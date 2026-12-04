
using System.Net;
using SmartPlantApi.Services;
using Xunit;

namespace SmartPlant.UnitTests
{
    public class PlantSearchServiceTests
    {
        [Fact]
        public async Task SearchPlants_ValidName_ReturnsPlant()
        {
            // Arrange: Simulerer et svar fra plante-API'et
            string json = """
            {
                "results": [
                    {
                        "id": 123,
                        "name": "Monstera deliciosa",
                        "preferred_common_name": "Swiss Cheese Plant",
                        "default_photo": {
                            "medium_url": "https://example.com/plant.jpg"
                        }
                    }
                ]
            }
            """;

            var handler = new FakeHttpHandler(json);
            var client = new HttpClient(handler);
            var service = new PlantSearchService(client);

            // Act: Søger efter Monstera
            var result = await service.SearchPlantsAsync("Monstera");

            // Assert: Kontrollerer resultatet
            Assert.Single(result);
            Assert.Equal(123, result[0].Id);
            Assert.Equal("Monstera deliciosa",
                         result[0].ScientificName);
            Assert.Equal("Swiss Cheese Plant",
                         result[0].CommonName);
        }

        // Simulerer det eksterne API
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
                    Content = new StringContent(_json)
                };

                return Task.FromResult(response);
            }
        }


        // Test 2: Tester, at API-fejl håndteres korrekt
        [Fact]
        public async Task Search_ApiUnavailable_Returns502()
        {
            // Arrange: Simulerer et eksternt API, der er nede
            var handler = new UnavailableHttpHandler();
            using var client = new HttpClient(handler);

            var service = new PlantSearchService(client);
            var controller =
                new SmartPlantApi.Controllers.PlantsController(service);

            // Act: Forsøger at søge efter Monstera
            var result = await controller.Search("Monstera");

            // Assert: Forventer HTTP 502
            var response =
                Assert.IsType<Microsoft.AspNetCore.Mvc.ObjectResult>(result);

            Assert.Equal(502, response.StatusCode);
        }

        // Simulerer et eksternt API, der ikke virker
        private class UnavailableHttpHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                return Task.FromResult(
                    new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
            }
        }


    }
}

