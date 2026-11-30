using System;
using Xunit;
using SmartPlantApi.Models;

namespace SmartPlant.UnitTests
{
    public class SensorConnectionTests
    {
        [Fact]
        public void IsConnected_RecentMeasurement_ReturnsTrue()
        {
            // Arrange
            SensorConnection connection = new SensorConnection();
            DateTime now = DateTime.UtcNow;
            connection.LastReceivedAt = now.AddSeconds(-10);

            // Act
            bool result = connection.IsConnected(now);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsConnected_OldMeasurement_ReturnsFalse()
        {
            // Arrange
            SensorConnection connection = new SensorConnection();
            DateTime now = DateTime.UtcNow;
            connection.LastReceivedAt = now.AddSeconds(-70);

            // Act
            bool result = connection.IsConnected(now);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsConnected_NewMeasurement_RestoresConnection()
        {
            // Arrange
            SensorConnection connection = new SensorConnection();
            DateTime now = DateTime.UtcNow;
            connection.LastReceivedAt = now.AddSeconds(-70);

            Assert.False(connection.IsConnected(now));

            // Act
            connection.LastReceivedAt = now;

            // Assert
            Assert.True(connection.IsConnected(now));
        }

        [Fact]
        public void IsConnected_NoMeasurement_ReturnsFalse()
        {
            // Arrange
            SensorConnection connection = new SensorConnection();

            // Act
            bool result = connection.IsConnected(DateTime.UtcNow);

            // Assert
            Assert.False(result);
        }
    }
}