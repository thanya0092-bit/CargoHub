using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class ShipmentItemServiceTests
{
    //Happy flows
    [Fact]
    public async Task GetShipmentItems_ShipmentExists_ReturnsItsItems()
    {
        var shipments = new TestRepository<Shipment>();
        shipments.Items.Add(new Shipment { Id = 1 });
        shipments.Items.Add(new Shipment { Id = 2 });
        var item = new TestRepository<Item>();
        item.Items.Add(new Item { Id = 1 });
        item.Items.Add(new Item { Id = 2 });
        var repository = new TestRepository<ShipmentItem>();
        repository.Items.Add(new ShipmentItem { Id = 1, ShipmentId = 1, ItemId = 1, Amount = 10 });
        repository.Items.Add(new ShipmentItem { Id = 2, ShipmentId = 1, ItemId = 2, Amount = 20 });
        var service = new ShipmentItemService(repository, shipments, item);
        var result = await service.GetAllAsync();
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].ShipmentId);
        Assert.Equal(1, result[0].ItemId);
    }

    [Fact]
    public async Task GetItems_ReturnsOnlyItemsOfThatShipment()
    {
        var shipments = new TestRepository<Shipment>();
        shipments.Items.Add(new Shipment { Id = 1 });
        shipments.Items.Add(new Shipment { Id = 2 });
        var item = new TestRepository<Item>();
        item.Items.Add(new Item { Id = 1 });
        item.Items.Add(new Item { Id = 2 });
        var repository = new TestRepository<ShipmentItem>();
        repository.Items.Add(new ShipmentItem { Id = 1, ShipmentId = 1, ItemId = 1, Amount = 10 });
        repository.Items.Add(new ShipmentItem { Id = 2, ShipmentId = 2, ItemId = 2, Amount = 20 });
        var service = new ShipmentItemService(repository, shipments, item);
        var result = await service.GetByShipmentIdAsync(1);
        Assert.Single(result);
        Assert.Equal(1, result[0].ShipmentId);
        Assert.Equal(1, result[0].ItemId);
    }

    [Fact]
    public async Task AddItem_ValidData_AddsShipmentItem()
    {
        var shipments = new TestRepository<Shipment>();
        shipments.Items.Add(new Shipment { Id = 1 });
        var item = new TestRepository<Item>();
        item.Items.Add(new Item { Id = 1 });
        var repository = new TestRepository<ShipmentItem>();
        var service = new ShipmentItemService(repository, shipments, item);
        var createDto = new CreateShipmentItemDto
        {
            ShipmentId = 1,
            ItemId = 1,
            Amount = 10
        };
        var result = await service.CreateAsync(createDto);
        Assert.NotNull(result);
        Assert.Single(repository.Items);
        Assert.Equal(1, result.ShipmentId);
        Assert.Equal(1, result.ItemId);
        Assert.Equal(10, result.Amount);
    }

    [Fact]
    public async Task UpdateItems_ValidData_ReplacesItems()
    {
        var shipments = new TestRepository<Shipment>();
        shipments.Items.Add(new Shipment { Id = 1 });
        var item = new TestRepository<Item>();
        item.Items.Add(new Item { Id = 1 });
        var repository = new TestRepository<ShipmentItem>();
        repository.Items.Add(new ShipmentItem { Id = 1, ShipmentId = 1, ItemId = 1, Amount = 10 });
        var service = new ShipmentItemService(repository, shipments, item);
        var updateDto = new UpdateShipmentItemDto
        {
            ShipmentId = 1,
            ItemId = 1,
            Amount = 20
        };
        var result = await service.UpdateAsync(1, updateDto);
        Assert.NotNull(result);
        Assert.Single(repository.Items);
        Assert.Equal(1, result.ShipmentId);
        Assert.Equal(1, result.ItemId);
        Assert.Equal(20, result.Amount);
    }

    //Alternative flows
    [Fact]
    public async Task GetItems_ShipmentDoesNotExist_ReturnsNotFound()
    {
        var shipments = new TestRepository<Shipment>();
        var item = new TestRepository<Item>();
        var repository = new TestRepository<ShipmentItem>();
        var service = new ShipmentItemService(repository, shipments, item);
        
        await Assert.ThrowsAsync<NotFoundException>(async () => await service.GetByShipmentIdAsync(999));
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task AddItem_ItemDoesNotExist_NotSaved()
    {
        var shipments = new TestRepository<Shipment>();
        shipments.Items.Add(new Shipment { Id = 1 });
        var item = new TestRepository<Item>();
        var repository = new TestRepository<ShipmentItem>();
        var service = new ShipmentItemService(repository, shipments, item);
        var createDto = new CreateShipmentItemDto
        {
            ShipmentId = 1,
            ItemId = 999,
            Amount = 10
        };

        await Assert.ThrowsAsync<BadRequestException>(
        () => service.CreateAsync(createDto));
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task AddItem_AmountZeroOrNegative_NotSaved()
    {
        var shipments = new TestRepository<Shipment>();
        shipments.Items.Add(new Shipment { Id = 1 });
        var item = new TestRepository<Item>();
        item.Items.Add(new Item { Id = 1 });
        var repository = new TestRepository<ShipmentItem>();
        var service = new ShipmentItemService(repository, shipments, item);
        var createDto = new CreateShipmentItemDto
        {
            ShipmentId = 1,
            ItemId = 1,
            Amount = 0
        };

        await Assert.ThrowsAsync<BadRequestException>(
        () => service.CreateAsync(createDto));
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task AddItem_ShipmentDoesNotExist_NotSaved()
    {
        var shipments = new TestRepository<Shipment>();
        var item = new TestRepository<Item>();
        item.Items.Add(new Item { Id = 1 });
        var repository = new TestRepository<ShipmentItem>();
        var service = new ShipmentItemService(repository, shipments, item);
        var createDto = new CreateShipmentItemDto
        {
            ShipmentId = 999,
            ItemId = 1,
            Amount = 10
        };

        await Assert.ThrowsAsync<BadRequestException>(
        () => service.CreateAsync(createDto));
        Assert.Empty(repository.Items);
    }

}