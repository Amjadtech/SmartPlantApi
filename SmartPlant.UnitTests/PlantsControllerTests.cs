
using Microsoft.AspNetCore.Mvc;
using SmartPlantApi.Controllers;
using SmartPlantApi.Services;
using Xunit;

namespace SmartPlant.UnitTests
{
    public class PlantsControllerTests
    {
        // Test 1: Brugeren søger uden et plantenavn
        [Fact]
        public async Task Search_EmptyName_ReturnsBadRequest()
        {
            // Arrange - Opretter controlleren
            var httpClient = new HttpClient();
            var service = new PlantSearchService(httpClient);
            var controller = new PlantsController(service);

            // Act - Søger uden at skrive et navn
            var result = await controller.Search("");

            // Assert - Forventer HTTP 400 Bad Request
            Assert.IsType<BadRequestObjectResult>(result);
        }

        // Test 2: Brugeren søger kun med mellemrum
        [Fact]
        public async Task Search_Whitespace_ReturnsBadRequest()
        {
            // Arrange
            var httpClient = new HttpClient();
            var service = new PlantSearchService(httpClient);
            var controller = new PlantsController(service);

            // Act
            var result = await controller.Search("   ");

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        // Test 3: Brugeren sender ikke noget plantenavn
        [Fact]
        public async Task Search_NullName_ReturnsBadRequest()
        {
            // Arrange
            var httpClient = new HttpClient();
            var service = new PlantSearchService(httpClient);
            var controller = new PlantsController(service);

            // Act
            var result = await controller.Search(null);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
