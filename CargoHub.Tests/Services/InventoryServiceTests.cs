using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class InventoryServiceTests
{

    [Fact]
    public async Task TaskGetAll_ReturnsAllInventories()
    {
        var repository = new TestRepository<Inventory>();
        repository.Items.Add(new Inventory { Id = 1 });
        repository.Items.Add(new Inventory { Id = 2 });
        var service = new InventoryService(repository, new TestRepository<Item>(), new TestRepository<Location>());

        var result = await service.GetAllAsync();
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetById_IdDoesNotExist_ReturnsNull()
    {
        var repository = new TestRepository<Inventory>();
        repository.Items.Add(new Inventory { Id = 1 });
        var service = new InventoryService(repository, new TestRepository<Item>(), new TestRepository<Location>());

        var result = await service.GetByIdAsync(999);
        Assert.Null(result);
    }

}