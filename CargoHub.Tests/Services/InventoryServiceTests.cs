using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class InventoryServiceTests
{
    //Happy flows
    [Fact]
    public async Task GetAll_ReturnsAllInventories()
    {
        var repository = new TestRepository<Inventory>();
        repository.Items.Add(new Inventory { Id = 1 });
        repository.Items.Add(new Inventory { Id = 2 });
        var service = new InventoryService(repository, new TestRepository<Item>(), new TestRepository<Location>());

        var result = await service.GetAllAsync();
        Assert.Equal(2, result.Count);
    }


    [Fact]
    public async Task GetById_IdExists_ReturnsInventory()
    {
        var repository = new TestRepository<Inventory>();
        repository.Items.Add(new Inventory { Id = 1 });
        var service = new InventoryService(repository, new TestRepository<Item>(), new TestRepository<Location>());

        var result = await service.GetByIdAsync(1);
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task Create_ValidData_AddsInventory()
    {
        var repository = new TestRepository<Inventory>();
        var repositoryI = new TestRepository<Item>();
        repositoryI.Items.Add(new Item { Id = 1});
        var repositoryL = new TestRepository<Location>();
        repositoryL.Items.Add(new Location { Id = 1});
        var service = new InventoryService(repository, repositoryI, repositoryL);
        var createDto = new CreateInventoryDto
        {
            ItemId = 1,
            LocationId = 1,
            QuantityOnHand = 100,
            QuantityExpected = 50,
            QuantityOrdered = 20,
            QuantityAllocated = 10
        } ;

        
        var before = DateTime.UtcNow;
        var result = await service.CreateAsync(createDto);
        var after = DateTime.UtcNow;
        Assert.NotNull(result);
        Assert.Single(repository.Items);
        Assert.Equal(1, result.ItemId);
        Assert.Equal(1, result.LocationId);
        Assert.Equal(100, result.QuantityOnHand);
        Assert.Equal(50, result.QuantityExpected);
        Assert.Equal(20, result.QuantityOrdered);
        Assert.Equal(10, result.QuantityAllocated);
        Assert.InRange(repository.Items[0].CreatedAt, before, after);
        Assert.InRange(repository.Items[0].UpdatedAt, before, after);
    }

    [Fact]
    public async Task Update_ValidData_ChangesQuantities()
    {
        var repository = new TestRepository<Inventory>();
        var created = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var repositoryI = new TestRepository<Item>();
        repositoryI.Items.Add(new Item { Id = 1, });
        var repositoryL = new TestRepository<Location>();
        repositoryL.Items.Add(new Location { Id = 1, });
        repository.Items.Add(new Inventory
        {
            Id = 1,
            ItemId = 1,
            LocationId = 1,
            QuantityOnHand = 100,
            QuantityExpected = 50,
            QuantityOrdered = 20,
            QuantityAllocated = 10,
            CreatedAt = created,
            UpdatedAt = created
        });
        var service = new InventoryService(repository, repositoryI, repositoryL);
        var updateDto = new UpdateInventoryDto
        {
            ItemId = 1,
            LocationId = 1,
            QuantityOnHand = 200,
            QuantityExpected = 100,
            QuantityOrdered = 40,
            QuantityAllocated = 20
        };

        var beforeUpdate = DateTime.UtcNow;
        var result = await service.UpdateAsync(1, updateDto);
        var afterUpdate = DateTime.UtcNow;

        Assert.NotNull(result);
        Assert.Equal(200, result.QuantityOnHand);
        Assert.Equal(100, result.QuantityExpected);
        Assert.Equal(40, result.QuantityOrdered);
        Assert.Equal(20, result.QuantityAllocated);
        Assert.Equal(created, repository.Items[0].CreatedAt);
        Assert.InRange(repository.Items[0].UpdatedAt, beforeUpdate, afterUpdate);
    }

    [Fact]
    public async Task Delete_IdExists_RemovesInventory()
    {
        var repository = new TestRepository<Inventory>();
        repository.Items.Add(new Inventory { Id = 1 });
        var service = new InventoryService(repository, new TestRepository<Item>(), new TestRepository<Location>());

        var result = await service.DeleteAsync(1);
        Assert.True(result);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task GetByItemId_ReturnsInventoriesForThatItem()
    {
        var repository = new TestRepository<Inventory>();
        var itemRepository = new TestRepository<Item>();
        itemRepository.Items.Add(new Item { Id = 1 });
        var locationRepository = new TestRepository<Location>();
        locationRepository.Items.Add(new Location { Id = 1 });
        locationRepository.Items.Add(new Location { Id = 2 });
        repository.Items.Add(new Inventory { Id = 1, ItemId = 1, LocationId = 1, QuantityOnHand = 10 });
        repository.Items.Add(new Inventory { Id = 2, ItemId = 1, LocationId = 2, QuantityOnHand = 20 });
        var service = new InventoryService(repository, itemRepository, locationRepository);

        var result = await service.GetByItemIdAsync(1);
        Assert.Equal(2, result.Count);
        Assert.All(result, i => Assert.Equal(1, i.ItemId));
    }

    [Fact]
    public async Task GetTotalsForItem_ReturnsTotalQuantitiesForThatItem()
    {
        var repository = new TestRepository<Inventory>();
        var itemRepository = new TestRepository<Item>();
        itemRepository.Items.Add(new Item { Id = 1 });
        var locationRepository = new TestRepository<Location>();
        locationRepository.Items.Add(new Location { Id = 1 });
        locationRepository.Items.Add(new Location { Id = 2 });
        repository.Items.Add(new Inventory { Id = 1, ItemId = 1, LocationId = 1, QuantityOnHand = 10, QuantityAllocated = 2});
        repository.Items.Add(new Inventory { Id = 2, ItemId = 1, LocationId = 2, QuantityOnHand = 20, QuantityAllocated = 3});
        var service = new InventoryService(repository, itemRepository, locationRepository);

        var result = await service.GetTotalsForItemAsync(1);
        Assert.Equal(25, result.TotalAvailable);
    }

    //Alternative flows
    [Fact]
    public async Task GetById_IdDoesNotExist_ReturnsNull()
    {
        var repository = new TestRepository<Inventory>();
        repository.Items.Add(new Inventory { Id = 1 });
        var service = new InventoryService(repository, new TestRepository<Item>(), new TestRepository<Location>());

        var result = await service.GetByIdAsync(999);
        Assert.Null(result);
    }

    [Fact]
    public async Task Create_ItemDoesNotExist_ThrowsException()
    {
        var repository = new TestRepository<Inventory>();
        var repositoryI = new TestRepository<Item>();
        var repositoryL = new TestRepository<Location>();
        repositoryL.Items.Add(new Location { Id = 1});
        var service = new InventoryService(repository, repositoryI, repositoryL);
        var createDto = new CreateInventoryDto
        {
            ItemId = 999,
            LocationId = 1,
            QuantityOnHand = 100,
            QuantityExpected = 50,
            QuantityOrdered = 20,
            QuantityAllocated = 10
        };

        await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(createDto));
    }

    [Fact]
    public async Task Create_LocationDoesNotExist_NotSaved()
    {
        var repository = new TestRepository<Inventory>();
        var repositoryI = new TestRepository<Item>();
        var repositoryL = new TestRepository<Location>();
        repositoryI.Items.Add(new Item { Id = 1 });
        var service = new InventoryService(repository, repositoryI, repositoryL);
        var createDto = new CreateInventoryDto
        {
            ItemId = 1,
            LocationId = 999,
            QuantityOnHand = 100,
            QuantityExpected = 50,
            QuantityOrdered = 20,
            QuantityAllocated = 10
        };

        await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(createDto));
    }

    [Fact]
    public async Task Create_SameItemAndLocation_ReturnsConflict ()
    {
        var repository = new TestRepository<Inventory>();
        var repositoryI = new TestRepository<Item>();
        repositoryI.Items.Add(new Item { Id = 1 });
        var repositoryL = new TestRepository<Location>();
        repositoryL.Items.Add(new Location { Id = 1 });
        repository.Items.Add(new Inventory
        {
            Id = 1,
            ItemId = 1,
            LocationId = 1,
            QuantityOnHand = 100,
            QuantityExpected = 50,
            QuantityOrdered = 20,
            QuantityAllocated = 10
        });
        var service = new InventoryService(repository, repositoryI, repositoryL);
        var createDto = new CreateInventoryDto
        {
            ItemId = 1,
            LocationId = 1,
            QuantityOnHand = 200,
            QuantityExpected = 100,
            QuantityOrdered = 40,
            QuantityAllocated = 20
        };

        await Assert.ThrowsAsync<ConflictException>(() => service.CreateAsync(createDto));
    }

    [Fact]
    public async Task Update_OnHandLowerThanAllocated_ReturnsNull()
    {
        var repository = new TestRepository<Inventory>();
        var created = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var repositoryI = new TestRepository<Item>();
        repositoryI.Items.Add(new Item { Id = 1, });
        var repositoryL = new TestRepository<Location>();
        repositoryL.Items.Add(new Location { Id = 1, });
        repository.Items.Add(new Inventory
        {
            Id = 1,
            ItemId = 1,
            LocationId = 1,
            QuantityOnHand = 100,
            QuantityExpected = 50,
            QuantityOrdered = 20,
            QuantityAllocated = 10,
            CreatedAt = created,
            UpdatedAt = created
        });
        var service = new InventoryService(repository, repositoryI, repositoryL);
        var updateDto = new UpdateInventoryDto
        {
            ItemId = 1,
            LocationId = 1,
            QuantityOnHand = 5,
            QuantityExpected = 100,
            QuantityOrdered = 40,
            QuantityAllocated = 20
        };

        await Assert.ThrowsAsync<ConflictException>(() => service.UpdateAsync(1, updateDto));
        Assert.Equal(100, repository.Items[0].QuantityOnHand);
        Assert.Equal(50, repository.Items[0].QuantityExpected);
    }

    [Fact]
    public async Task Update_IdDoesNotExist_NotSaved()
    {
        var repository = new TestRepository<Inventory>();
        var repositoryL = new TestRepository<Location>();
        repositoryL.Items.Add(new Location { Id = 1, });
        var service = new InventoryService(repository, new TestRepository<Item>(), repositoryL);
        var updateDto = new UpdateInventoryDto
        {
            ItemId = 1,
            LocationId = 1,
            QuantityOnHand = 200,
            QuantityExpected = 100,
            QuantityOrdered = 40,
            QuantityAllocated = 20
        };

        await Assert.ThrowsAsync<BadRequestException>(() => service.UpdateAsync(999, updateDto));
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task GetByItem_ItemDoesNotExist_ReturnsNotFound()
    {
        var repository = new TestRepository<Inventory>();
        var itemRepository = new TestRepository<Item>();
        var locationRepository = new TestRepository<Location>();
        var service = new InventoryService(repository, itemRepository, locationRepository);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByItemIdAsync(999));
    }

    [Fact]
    public async Task GetTotalsForItem_ItemDoesNotExist_ReturnsNotFound()
    {
        var repository = new TestRepository<Inventory>();
        var itemRepository = new TestRepository<Item>();
        var locationRepository = new TestRepository<Location>();
        var service = new InventoryService(repository, itemRepository, locationRepository);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetTotalsForItemAsync(999));
    }
}
