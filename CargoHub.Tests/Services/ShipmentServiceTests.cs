using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class ShipmentServiceTests
{
    //Happy flows
    [Fact]
    public async Task GetAll_ReturnsAllShipments()
    {
        var repository = new TestRepository<Shipment>();
        repository.Items.Add(new Shipment { Id = 1 });
        repository.Items.Add(new Shipment { Id = 2 });
        var service = new ShipmentService(repository, new TestRepository<Order>());

        var result = await service.GetAllAsync();
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetById_IdExists_ReturnsShipment()
    {
        var repository = new TestRepository<Shipment>();
        repository.Items.Add(new Shipment { Id = 1 });
        var service = new ShipmentService(repository, new TestRepository<Order>());

        var result = await service.GetByIdAsync(1);
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task Create_ValidData_AddsShipment()
    {
        var repository = new TestRepository<Shipment>();
        var repositoryOrder = new TestRepository<Order>();
        repositoryOrder.Items.Add(new Order { Id = 1});
        var service = new ShipmentService(repository, repositoryOrder);
        var createDto = new CreateShipmentDto
        {
            OrderId = 1,
            Reference = "SHIP-001",
            ShipmentType = "Incoming",
            // No shipmentdate cuz is optional so testing if it can be null
            ShipmentStatus = "Scheduled",
            CarrierName = "FedEx",
            ShippingMethod = "Ground",
            PaymentType = "Prepaid"
        };

        
        var before = DateTime.UtcNow;
        var result = await service.CreateAsync(createDto);
        var after = DateTime.UtcNow;
        Assert.NotNull(result);
        Assert.Single(repository.Items);
        Assert.Equal(1, result.OrderId);
        Assert.Equal("SHIP-001", repository.Items[0].Reference);
        Assert.Equal("Incoming", repository.Items[0].ShipmentType);
        Assert.Equal("Scheduled", repository.Items[0].ShipmentStatus);
        Assert.Equal("FedEx", repository.Items[0].CarrierName);
        Assert.Equal("Ground", repository.Items[0].ShippingMethod);
        Assert.Equal("Prepaid", repository.Items[0].PaymentType);
        Assert.InRange(repository.Items[0].CreatedAt, before, after);
        Assert.InRange(repository.Items[0].UpdatedAt, before, after);
    }

    [Fact]
    public async Task Update_StatusChanged_SavesNewStatus()
    {
        var repository = new TestRepository<Shipment>();
        repository.Items.Add(new Shipment
        {
            Id = 1,
            OrderId = 1,
            Reference = "SHIP-001",
            ShipmentType = "Incoming",
            ShipmentStatus = "Scheduled",
            CarrierName = "FedEx",
            ShippingMethod = "Ground",
            PaymentType = "Prepaid"
        });
        var repositoryOrder = new TestRepository<Order>();
        repositoryOrder.Items.Add(new Order { Id = 1});
        var service = new ShipmentService(repository, repositoryOrder);
        var updateDto = new UpdateShipmentDto
        {
            OrderId = 1,
            Reference = "SHIP-001",
            ShipmentType = "Incoming",
            ShipmentStatus = "In Transit",
            CarrierName = "FedEx",
            ShippingMethod = "Ground",
            PaymentType = "Prepaid"
        };

        
        var before = DateTime.UtcNow;
        var result = await service.UpdateAsync(1, updateDto);
        var after = DateTime.UtcNow;
        Assert.NotNull(result);
        Assert.Single(repository.Items);
        Assert.Equal(1, result.OrderId);
        Assert.Equal("In Transit", repository.Items[0].ShipmentStatus);
        Assert.InRange(repository.Items[0].UpdatedAt, before, after);
    }

    [Fact]
    public async Task Delete_IdExists_RemovesShipment()
    {
        var repository = new TestRepository<Shipment>();
        repository.Items.Add(new Shipment { Id = 1 });
        var service = new ShipmentService(repository, new TestRepository<Order>());

        var result = await service.DeleteAsync(1);
        Assert.True(result);
        Assert.Empty(repository.Items);
    }

    //Alternative flows
    [Fact]
    public async Task GetById_IdDoesNotExist_ReturnsNull()
    {
        var repository = new TestRepository<Shipment>();
        repository.Items.Add(new Shipment { Id = 1 });
        var service = new ShipmentService(repository, new TestRepository<Order>());

        var result = await service.GetByIdAsync(999);
        Assert.Null(result);
    }

    [Fact]
    public async Task Create_OrderDoesNotExist_ThrowsBadRequestException()
    {
        var repository = new TestRepository<Shipment>();
        var repositoryOrder = new TestRepository<Order>();
        var service = new ShipmentService(repository, repositoryOrder);
        var createDto = new CreateShipmentDto
        {
            OrderId = 999,
            Reference = "SHIP-001",
            ShipmentType = "Incoming",
            ShipmentStatus = "Scheduled",
            CarrierName = "FedEx",
            ShippingMethod = "Ground",
            PaymentType = "Prepaid"
        };

        await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(createDto));
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task Update_IdDoesNotExist_ReturnsNotFound()
    {
        var repository = new TestRepository<Shipment>();
        var repositoryOrder = new TestRepository<Order>();
        var service = new ShipmentService(repository, repositoryOrder);
        var updateDto = new UpdateShipmentDto
        {
            OrderId = 1,
            Reference = "SHIP-001",
            ShipmentType = "Incoming",
            ShipmentStatus = "In Transit",
            CarrierName = "FedEx",
            ShippingMethod = "Ground",
            PaymentType = "Prepaid"
        };

        var result = await service.UpdateAsync(999, updateDto);
        Assert.Null(result);
    }

    [Fact]
    public async Task Delete_IdDoesNotExist_ReturnsFalse()
    {
        var repository = new TestRepository<Shipment>();
        var service = new ShipmentService(repository, new TestRepository<Order>());

        var result = await service.DeleteAsync(999);
        Assert.False(result);
    }

}