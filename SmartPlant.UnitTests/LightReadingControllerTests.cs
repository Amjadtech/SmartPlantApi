using Microsoft.AspNetCore.Mvc;
using SmartPlantApi.Controllers;
using SmartPlantApi.Dtos;
using Xunit;

namespace SmartPlant.UnitTests
{
    public class LightReadingControllerTests
    {
        [Fact]
        public void GetLatest_ReturnsOk()
        {
             // Arrange
             var controller = new LightReadingController();
            // Act
            var result = controller.GetLatest();
            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        // test for at sikre, at GetLatest returnerer korrekt lysdata
        [Fact]
        public void GetLatest_ReturnsCorrectLightData()
        {
            // Arrange
            var controller = new LightReadingController();

            // Act
            var result = controller.GetLatest();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var reading = Assert.IsType<LatestLightReadingResponse>(
                okResult.Value);

            Assert.Equal(650, reading.LightLevelLux);

            Assert.NotEqual(default, reading.RecordedAt);
        }

        // test for at sikre, at GetLatest returnerer korrekt status baseret på lysniveauet
        [Fact]
        public void GetLatest_ReturnsLightStatus()
        {
            // Arrange
            var controller = new LightReadingController();

            // Act
            var result = controller.GetLatest();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            var reading = Assert.IsType<LatestLightReadingResponse>(
                okResult.Value);

            Assert.Equal("Passende", reading.Status);
        }




    }
}
