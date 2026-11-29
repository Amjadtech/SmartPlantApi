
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
    }
}

