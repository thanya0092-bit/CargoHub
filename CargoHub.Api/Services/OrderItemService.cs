using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;
using CargoHub.Api.Exceptions;

namespace CargoHub.Api.Services;

public class OrderItemService : IOrderItemService
{
    private readonly IRepository<OrderItem> _orderItems;
    private readonly  IRepository<Order> _orders;
    private readonly IRepository<Item> _items;

    public OrderItemService(IRepository<OrderItem> orderItems, IRepository<Order> orders, IRepository<Item> items)
    {
        _orderItems = orderItems;
        _orders = orders;
        _items = items;
    }

    public async Task<List<OrderItemDto>> GetAllAsync()
    {
        var orderItems = await _orderItems.GetAllAsync();
        return orderItems.Select(ToDto).ToList();
    }

    public async Task<OrderItemDto?> GetByIdAsync(int id)
    {
        var orderItem = await _orderItems.GetByIdAsync(id);
        return orderItem is null ? null : ToDto(orderItem);
    }

    public async Task<OrderItemDto> CreateAsync(CreateOrderItemDto dto)
    {
        var item = await _items.GetByIdAsync(dto.ItemId);
        if (item is null)
        {
            throw new BadRequestException($"There is no item with id {dto.ItemId}");
        }

        var order = await _orders.GetByIdAsync(dto.OrderId);
        if (order is null)
        {
            throw new BadRequestException($"There is no order with id {dto.OrderId}");
        }


        var newOrderItem = new OrderItem
        {
            OrderId = dto.OrderId,
            ItemId = dto.ItemId,
            Amount = dto.Amount,
            UnitPrice = dto.UnitPrice
        };

        _orderItems.Add(newOrderItem);
        await _orderItems.SaveChangesAsync();

        return ToDto(newOrderItem);
    }

    public async Task<OrderItemDto?> UpdateAsync(int id, UpdateOrderItemDto dto)
    {
        var orderItem = await _orderItems.GetByIdAsync(id);
        if (orderItem is null) return null;

        orderItem.Amount = dto.Amount;
        orderItem.UnitPrice = dto.UnitPrice;


        _orderItems.Update(orderItem);
        await _orderItems.SaveChangesAsync();

        return ToDto(orderItem);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var orderItem = await _orderItems.GetByIdAsync(id);
        if (orderItem is null) return false;

        _orderItems.Delete(orderItem);
        await _orderItems.SaveChangesAsync();

        return true;
    }

    private static OrderItemDto ToDto(OrderItem orderItem) => new()
    {
        Id = orderItem.Id,
        OrderId = orderItem.OrderId,
        ItemId = orderItem.ItemId,
        Amount = orderItem.Amount,
        UnitPrice = orderItem.UnitPrice
    };
}