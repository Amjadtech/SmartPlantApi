
using Xunit;
using Microsoft.AspNetCore.Mvc;
using SmartPlantApi.Controllers;
using SmartPlantApi.Models;
using SmartPlantApi.Repositories;

namespace SmartPlant.UnitTests;

public class SavedPlantsControllerTests
{
    [Fact]
    public async Task AddPlant_MissingCareNeeds_ReturnsBadRequest()
    {
        // Arrange: Opretter controlleren med et test-repository.
        var repository = new FakePlantRepository();
        var controller = new SavedPlantsController(repository);

        // Planten mangler jordfugtighed og lysbehov.
        var plant = new Plant
        {
            Name = "Monstera"
        };

        // Act: Forsøger at gemme planten.
        var result = await controller.AddPlant(plant);

        // Assert: Forventer 400 Bad Request.
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    // Test-repository, som ikke bruger den rigtige database.
    private class FakePlantRepository : IPlantRepository
    {
        public Task<Plant> AddAsync(Plant plant)
        {
            return Task.FromResult(plant);
        }

        public Task<List<Plant>> GetAllAsync()
        {
            return Task.FromResult(new List<Plant>());
        }
    }
}

