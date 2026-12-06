using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class OrdersServiceTests
{
    [Fact]
    public async Task GetAllAsyncReturnsAllOrders()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryOrder.Items.Add(new Order { Id = 1 });
        repositoryOrder.Items.Add(new Order { Id = 2 });

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetByIdAsyncValidOrder()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryOrder.Items.Add(new Order { Id = 1 });
        repositoryOrder.Items.Add(new Order { Id = 2 });
        repositoryOrder.Items.Add(new Order { Id = 3 });
        repositoryOrder.Items.Add(new Order { Id = 4 });

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act
        var result = await service.GetByIdAsync(4);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(4, result.Id);
    }

    [Fact]
    public async Task GetByIdAsyncOrderIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryOrder.Items.Add(new Order { Id = 1 });

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act
        var result = await service.GetByIdAsync(4);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsyncValidOrder()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });
        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });

        CreateOrdersDto newOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-666666",
            ShippingNotes = null,
            WarehouseId = 1,
            ShipToClientId = null,
            BillToClientId = null
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act
        var result = await service.CreateAsync(newOrder);

        // Assert
        Assert.Single(repositoryOrder.Items);
        Assert.Equal(1, repositoryOrder.Items[0].ClientId);
        Assert.Equal(1, result.ClientId);
        Assert.Equal(1, result.WarehouseId);
        Assert.Equal("PO-666666", result.CustomerPoNumber);
        Assert.Equal("Pending", result.OrderStatus);
        Assert.Equal("ORD-000000", result.Reference);
        Assert.Null(result.ShipToClientId);
        Assert.Null(result.BillToClientId);
    }

    [Fact]
    public async Task CreateAsyncValidOrderWithShipAndBillId()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });
        repositoryClient.Items.Add(new Client { Id = 2 });
        repositoryClient.Items.Add(new Client { Id = 3 });
        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });

        CreateOrdersDto newOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-666666",
            ShippingNotes = null,
            WarehouseId = 1,
            ShipToClientId = 2,
            BillToClientId = 3
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act
        var result = await service.CreateAsync(newOrder);

        // Assert
        Assert.Single(repositoryOrder.Items);
        Assert.Equal(1, repositoryOrder.Items[0].ClientId);
        Assert.Equal("PO-666666", result.CustomerPoNumber);
        Assert.Equal("Pending", result.OrderStatus);
        Assert.Equal("ORD-000000", result.Reference);
        Assert.Equal(2, result.ShipToClientId);
        Assert.Equal(3, result.BillToClientId);
        Assert.Equal(2, repositoryOrder.Items[0].ShipToClientId);
        Assert.Equal(3, repositoryOrder.Items[0].BillToClientId);
    }

    [Fact]
    public async Task CreateAsyncClientIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });

        CreateOrdersDto newOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-666666",
            ShippingNotes = null,
            WarehouseId = 1
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(newOrder));
        Assert.Equal("There is no client with id 1", ex.Message);
        Assert.Empty(repositoryOrder.Items);
    }

    [Fact]
    public async Task CreateAsyncWarehouseIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });

        CreateOrdersDto newOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-666666",
            ShippingNotes = null,
            WarehouseId = 1
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(newOrder));
        Assert.Equal("There is no warehouse with id 1", ex.Message);
        Assert.Empty(repositoryOrder.Items);
    }

    [Fact]
    public async Task CreateAsyncClientShipIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });
        repositoryClient.Items.Add(new Client { Id = 3 });
        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });

        CreateOrdersDto newOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-666666",
            ShippingNotes = null,
            WarehouseId = 1,
            ShipToClientId = 2,
            BillToClientId = 3
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(newOrder));
        Assert.Equal("There is no ship to client with id 2", ex.Message);
        Assert.Empty(repositoryOrder.Items);
    }

    [Fact]
    public async Task CreateAsyncClientBillIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });
        repositoryClient.Items.Add(new Client { Id = 2 });
        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });

        CreateOrdersDto newOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-666666",
            ShippingNotes = null,
            WarehouseId = 1,
            ShipToClientId = 2,
            BillToClientId = 3
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(newOrder));
        Assert.Equal("There is no bill to client with id 3", ex.Message);
        Assert.Empty(repositoryOrder.Items);
    }

    [Fact]
    public async Task UpdateAsyncValidOrder()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });
        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });

        repositoryOrder.Items.Add(new Order
        {
            Id = 1,
            ClientId = 1,
            WarehouseId = 1,
            CustomerPoNumber = "PO-666666",
            OrderStatus = "Pending"
        });

        UpdateOrdersDto updatedOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-777777",
            OrderStatus = "Shipped",
            ShippingNotes = null,
            WarehouseId = 1
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act
        var result = await service.UpdateAsync(1, updatedOrder);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("PO-777777", result.CustomerPoNumber);
        Assert.Equal("Shipped", result.OrderStatus);
        Assert.Equal("PO-777777", repositoryOrder.Items[0].CustomerPoNumber);
        Assert.Equal("Shipped", repositoryOrder.Items[0].OrderStatus);
    }

    [Fact]
    public async Task UpdateAsyncValidOrderWithShipAndBillId()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });
        repositoryClient.Items.Add(new Client { Id = 2 });
        repositoryClient.Items.Add(new Client { Id = 3 });
        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });

        repositoryOrder.Items.Add(new Order
        {
            Id = 1,
            ClientId = 1,
            WarehouseId = 1,
            CustomerPoNumber = "PO-666666",
            OrderStatus = "Pending"
        });

        UpdateOrdersDto updatedOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-777777",
            OrderStatus = "Shipped",
            ShippingNotes = null,
            WarehouseId = 1,
            ShipToClientId = 2,
            BillToClientId = 3
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act
        var result = await service.UpdateAsync(1, updatedOrder);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.ShipToClientId);
        Assert.Equal(3, result.BillToClientId);
        Assert.Equal(2, repositoryOrder.Items[0].ShipToClientId);
        Assert.Equal(3, repositoryOrder.Items[0].BillToClientId);
    }

    [Fact]
    public async Task UpdateAsyncOrderIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });
        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });

        repositoryOrder.Items.Add(new Order
        {
            Id = 1,
            ClientId = 1,
            WarehouseId = 1,
            CustomerPoNumber = "PO-666666",
            OrderStatus = "Pending"
        });

        UpdateOrdersDto updatedOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-777777",
            OrderStatus = "Shipped",
            ShippingNotes = null,
            WarehouseId = 1
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act
        var result = await service.UpdateAsync(5, updatedOrder);

        // Assert
        Assert.Null(result);
        Assert.Equal("PO-666666", repositoryOrder.Items[0].CustomerPoNumber);
    }

    [Fact]
    public async Task UpdateAsyncClientIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });

        repositoryOrder.Items.Add(new Order
        {
            Id = 1,
            ClientId = 1,
            WarehouseId = 1,
            CustomerPoNumber = "PO-666666",
            OrderStatus = "Pending"
        });

        UpdateOrdersDto updatedOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-777777",
            OrderStatus = "Shipped",
            ShippingNotes = null,
            WarehouseId = 1
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => service.UpdateAsync(1, updatedOrder));
        Assert.Equal("There is no client with id 1", ex.Message);
        Assert.Equal("PO-666666", repositoryOrder.Items[0].CustomerPoNumber);
    }

    [Fact]
    public async Task UpdateAsyncWarehouseIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });

        repositoryOrder.Items.Add(new Order
        {
            Id = 1,
            ClientId = 1,
            WarehouseId = 1,
            CustomerPoNumber = "PO-666666",
            OrderStatus = "Pending"
        });

        UpdateOrdersDto updatedOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-777777",
            OrderStatus = "Shipped",
            ShippingNotes = null,
            WarehouseId = 1
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => service.UpdateAsync(1, updatedOrder));
        Assert.Equal("There is no warehouse with id 1", ex.Message);
        Assert.Equal("PO-666666", repositoryOrder.Items[0].CustomerPoNumber);
    }

    [Fact]
    public async Task UpdateAsyncClientShipIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });
        repositoryClient.Items.Add(new Client { Id = 3 });
        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });

        repositoryOrder.Items.Add(new Order
        {
            Id = 1,
            ClientId = 1,
            WarehouseId = 1,
            CustomerPoNumber = "PO-666666",
            OrderStatus = "Pending"
        });

        UpdateOrdersDto updatedOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-777777",
            OrderStatus = "Shipped",
            ShippingNotes = null,
            WarehouseId = 1,
            ShipToClientId = 2,
            BillToClientId = 3
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => service.UpdateAsync(1, updatedOrder));
        Assert.Equal("There is no ship to client with id 2", ex.Message);
        Assert.Equal("PO-666666", repositoryOrder.Items[0].CustomerPoNumber);
    }

    [Fact]
    public async Task UpdateAsyncClientBillIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryClient.Items.Add(new Client { Id = 1 });
        repositoryClient.Items.Add(new Client { Id = 2 });
        repositoryWarehouse.Items.Add(new Warehouse { Id = 1 });
        
        repositoryOrder.Items.Add(new Order
        {
            Id = 1,
            ClientId = 1,
            WarehouseId = 1,
            CustomerPoNumber = "PO-666666",
            OrderStatus = "Pending"
        });

        UpdateOrdersDto updatedOrder = new()
        {
            ClientId = 1,
            RequestDate = new DateTime(2025, 3, 29, 21, 49, 15, DateTimeKind.Utc),
            CustomerPoNumber = "PO-777777",
            OrderStatus = "Shipped",
            ShippingNotes = null,
            WarehouseId = 1,
            ShipToClientId = 2,
            BillToClientId = 3
        };

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => service.UpdateAsync(1, updatedOrder));
        Assert.Equal("There is no bill to client with id 3", ex.Message);
        Assert.Equal("PO-666666", repositoryOrder.Items[0].CustomerPoNumber);
    }

    [Fact]
    public async Task DeleteAsyncValidOrder()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryOrder.Items.Add(new Order
        {
            Id = 1,
            ClientId = 1,
            WarehouseId = 1,
            CustomerPoNumber = "PO-666666"
        });

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act
        var result = await service.DeleteAsync(1);

        // Assert
        Assert.True(result);
        Assert.Empty(repositoryOrder.Items);
    }

    [Fact]
    public async Task DeleteAsyncOrderIdDoesNotExist()
    {
        // Arrange
        var repositoryOrder = new TestRepository<Order>();
        var repositoryClient = new TestRepository<Client>();
        var repositoryWarehouse = new TestRepository<Warehouse>();

        repositoryOrder.Items.Add(new Order
        {
            Id = 1,
            ClientId = 1,
            WarehouseId = 1,
            CustomerPoNumber = "PO-666666"
        });

        var service = new OrdersService(repositoryOrder, repositoryClient, repositoryWarehouse);

        // Act
        var result = await service.DeleteAsync(5);

        // Assert
        Assert.False(result);
        Assert.Single(repositoryOrder.Items);
    }
}
