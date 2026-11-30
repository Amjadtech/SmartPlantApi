
using SmartPlantApi.Services;
using Xunit;

namespace SmartPlant.UnitTests
{
    public class LightLevelServiceTests
    {
        [Theory]
        [InlineData(200, 400, 800, "Lavt")]
        [InlineData(600, 400, 800, "Passende")]
        [InlineData(1000, 400, 800, "Højt")]
        public void GetStatus_ReturnsCorrectStatus(
            double lightLevel,
            double minLight,
            double maxLight,
            string expected)
        {
            // Arrange
            var service = new LightLevelService();

            // Act
            var result = service.GetStatus(
                lightLevel, minLight, maxLight);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
