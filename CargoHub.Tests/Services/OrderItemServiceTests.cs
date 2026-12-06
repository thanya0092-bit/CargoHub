using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class OrderItemServiceTests
{
    [Fact]
    public async Task GetAllAsyncReturnsAllOrderItems()
    {
        // Arrange
        var repositoryOrderItem = new TestRepository<OrderItem>();
        var repositoryOrder = new TestRepository<Order>();
        var repositoryItem = new TestRepository<Item>();

        repositoryOrderItem.Items.Add(new OrderItem { Id = 1 });
        repositoryOrderItem.Items.Add(new OrderItem { Id = 2 });

        var service = new OrderItemService(repositoryOrderItem, repositoryOrder, repositoryItem);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetByIdAsyncValidOrderItem()
    {
        // Arrange
        var repositoryOrderItem = new TestRepository<OrderItem>();
        var repositoryOrder = new TestRepository<Order>();
        var repositoryItem = new TestRepository<Item>();

        repositoryOrderItem.Items.Add(new OrderItem { Id = 1 });
        repositoryOrderItem.Items.Add(new OrderItem { Id = 2 });
        repositoryOrderItem.Items.Add(new OrderItem { Id = 3 });

        var service = new OrderItemService(repositoryOrderItem, repositoryOrder, repositoryItem);

        // Act
        var result = await service.GetByIdAsync(3);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Id);
    }

    [Fact]
    public async Task GetByIdAsyncOrderItemIdDoesNotExist()
    {
        // Arrange
        var repositoryOrderItem = new TestRepository<OrderItem>();
        var repositoryOrder = new TestRepository<Order>();
        var repositoryItem = new TestRepository<Item>();

        repositoryOrderItem.Items.Add(new OrderItem { Id = 1 });

        var service = new OrderItemService(repositoryOrderItem, repositoryOrder, repositoryItem);

        // Act
        var result = await service.GetByIdAsync(5);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsyncValidOrderItem()
    {
        // Arrange
        var repositoryOrderItem = new TestRepository<OrderItem>();
        var repositoryOrder = new TestRepository<Order>();
        var repositoryItem = new TestRepository<Item>();

        repositoryOrder.Items.Add(new Order { Id = 1 });
        repositoryItem.Items.Add(new Item { Id = 1 });

        CreateOrderItemDto newOrderItem = new()
        {
            OrderId = 1,
            ItemId = 1,
            Amount = 5,
            UnitPrice = 12.50m
        };

        var service = new OrderItemService(repositoryOrderItem, repositoryOrder, repositoryItem);

        // Act
        var result = await service.CreateAsync(newOrderItem);

        // Assert
        Assert.Single(repositoryOrderItem.Items);
        Assert.Equal(1, repositoryOrderItem.Items[0].OrderId);
        Assert.Equal(1, repositoryOrderItem.Items[0].ItemId);
        Assert.Equal(1, result.OrderId);
        Assert.Equal(1, result.ItemId);
        Assert.Equal(5, result.Amount);
        Assert.Equal(12.50m, result.UnitPrice);
    }

    [Fact]
    public async Task CreateAsyncItemIdDoesNotExist()
    {
        // Arrange
        var repositoryOrderItem = new TestRepository<OrderItem>();
        var repositoryOrder = new TestRepository<Order>();
        var repositoryItem = new TestRepository<Item>();

        repositoryOrder.Items.Add(new Order { Id = 1 });

        CreateOrderItemDto newOrderItem = new()
        {
            OrderId = 1,
            ItemId = 1,
            Amount = 5,
            UnitPrice = 12.50m
        };

        var service = new OrderItemService(repositoryOrderItem, repositoryOrder, repositoryItem);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(newOrderItem));
        Assert.Equal("There is no item with id 1", ex.Message);
        Assert.Empty(repositoryOrderItem.Items);
    }

    [Fact]
    public async Task CreateAsyncOrderIdDoesNotExist()
    {
        // Arrange
        var repositoryOrderItem = new TestRepository<OrderItem>();
        var repositoryOrder = new TestRepository<Order>();
        var repositoryItem = new TestRepository<Item>();

        repositoryItem.Items.Add(new Item { Id = 1 });

        CreateOrderItemDto newOrderItem = new()
        {
            OrderId = 1,
            ItemId = 1,
            Amount = 5,
            UnitPrice = 12.50m
        };

        var service = new OrderItemService(repositoryOrderItem, repositoryOrder, repositoryItem);

        // Act + Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => service.CreateAsync(newOrderItem));
        Assert.Equal("There is no order with id 1", ex.Message);
        Assert.Empty(repositoryOrderItem.Items);
    }

    [Fact]
    public async Task UpdateAsyncValidOrderItem()
    {
        // Arrange
        var repositoryOrderItem = new TestRepository<OrderItem>();
        var repositoryOrder = new TestRepository<Order>();
        var repositoryItem = new TestRepository<Item>();

        repositoryOrderItem.Items.Add(new OrderItem
        {
            Id = 1,
            OrderId = 1,
            ItemId = 1,
            Amount = 5,
            UnitPrice = 12.50m
        });

        UpdateOrderItemDto updatedOrderItem = new()
        {
            Amount = 10,
            UnitPrice = 15.00m
        };

        var service = new OrderItemService(repositoryOrderItem, repositoryOrder, repositoryItem);

        // Act
        var result = await service.UpdateAsync(1, updatedOrderItem);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(10, result.Amount);
        Assert.Equal(15.00m, result.UnitPrice);
        Assert.Equal(1, result.OrderId);
        Assert.Equal(1, result.ItemId);
        Assert.Equal(10, repositoryOrderItem.Items[0].Amount);
        Assert.Equal(15.00m, repositoryOrderItem.Items[0].UnitPrice);
    }

    [Fact]
    public async Task UpdateAsyncOrderItemIdDoesNotExist()
    {
        // Arrange
        var repositoryOrderItem = new TestRepository<OrderItem>();
        var repositoryOrder = new TestRepository<Order>();
        var repositoryItem = new TestRepository<Item>();

        repositoryOrderItem.Items.Add(new OrderItem
        {
            Id = 1,
            OrderId = 1,
            ItemId = 1,
            Amount = 5,
            UnitPrice = 12.50m
        });

        UpdateOrderItemDto updatedOrderItem = new()
        {
            Amount = 10,
            UnitPrice = 15.00m
        };

        var service = new OrderItemService(repositoryOrderItem, repositoryOrder, repositoryItem);

        // Act
        var result = await service.UpdateAsync(5, updatedOrderItem);

        // Assert
        Assert.Null(result);
        Assert.Equal(5, repositoryOrderItem.Items[0].Amount);
        Assert.Equal(12.50m, repositoryOrderItem.Items[0].UnitPrice);
    }

    [Fact]
    public async Task DeleteAsyncValidOrderItem()
    {
        // Arrange
        var repositoryOrderItem = new TestRepository<OrderItem>();
        var repositoryOrder = new TestRepository<Order>();
        var repositoryItem = new TestRepository<Item>();

        repositoryOrderItem.Items.Add(new OrderItem
        {
            Id = 1,
            OrderId = 1,
            ItemId = 1,
            Amount = 5,
            UnitPrice = 12.50m
        });

        var service = new OrderItemService(repositoryOrderItem, repositoryOrder, repositoryItem);

        // Act
        var result = await service.DeleteAsync(1);

        // Assert
        Assert.True(result);
        Assert.Empty(repositoryOrderItem.Items);
    }

    [Fact]
    public async Task DeleteAsyncOrderItemIdDoesNotExist()
    {
        // Arrange
        var repositoryOrderItem = new TestRepository<OrderItem>();
        var repositoryOrder = new TestRepository<Order>();
        var repositoryItem = new TestRepository<Item>();

        repositoryOrderItem.Items.Add(new OrderItem
        {
            Id = 1,
            OrderId = 1,
            ItemId = 1,
            Amount = 5,
            UnitPrice = 12.50m
        });

        var service = new OrderItemService(repositoryOrderItem, repositoryOrder, repositoryItem);

        // Act
        var result = await service.DeleteAsync(5);

        // Assert
        Assert.False(result);
        Assert.Single(repositoryOrderItem.Items);
    }
}
