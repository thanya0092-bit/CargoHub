using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;
using CargoHub.Api.Exceptions;

namespace CargoHub.Api.Services;

public class OrdersService : IOrdersService
{
    private readonly IRepository<Order> _orders;
    private readonly IRepository<Client> _clients;
    private readonly IRepository<Warehouse> _warehouses;


    public OrdersService(IRepository<Order> orders, IRepository<Client> clients, IRepository<Warehouse> warehouses)
    {
        _orders = orders;
        _clients = clients;
        _warehouses = warehouses;
    }

    public async Task<List<OrdersDto>> GetAllAsync()
    {
        var orders = await _orders.GetAllAsync();
        return orders.Select(ToDto).ToList();
    }

    public async Task<OrdersDto?> GetByIdAsync(int id)
    {
        var order = await _orders.GetByIdAsync(id);
        return order is null ? null : ToDto(order);
    }

    public async Task<OrdersDto> CreateAsync(CreateOrdersDto dto)
    {
        var client = await _clients.GetByIdAsync(dto.ClientId);
        if (client is null)
        {
            throw new BadRequestException($"There is no client with id {dto.ClientId}");
        }

        var warehouse = await _warehouses.GetByIdAsync(dto.WarehouseId);
        if (warehouse is null)
        {
            throw new BadRequestException($"There is no warehouse with id {dto.WarehouseId}");
        }

        if (dto.ShipToClientId != null)
        {
            var shipToClient = await _clients.GetByIdAsync(dto.ShipToClientId.Value); // .Value 
            if (shipToClient is null)
            {
                throw new BadRequestException($"There is no ship to client with id {dto.ShipToClientId}");
            }
        }

        if (dto.BillToClientId != null)
        {
            var billToClient = await _clients.GetByIdAsync(dto.BillToClientId.Value);
            if (billToClient is null)
            {
                throw new BadRequestException($"There is no bill to client with id {dto.BillToClientId}");
            }
        }

        var now = DateTime.UtcNow;
        var order = new Order
        {
            ClientId = dto.ClientId,
            OrderDate = now,
            RequestDate = dto.RequestDate.Value,
            Reference = string.Empty,
            CustomerPoNumber = dto.CustomerPoNumber,
            OrderStatus = "Pending",
            ShippingNotes = dto.ShippingNotes,
            WarehouseId = dto.WarehouseId,
            ShipToClientId = dto.ShipToClientId,
            BillToClientId = dto.BillToClientId,
            CreatedAt = now,
            UpdatedAt = now
        };

        _orders.Add(order);
        await _orders.SaveChangesAsync();

        // id word pas na het opslaan aangemaakt daarna word kan reference pas worden aangemaakt
        order.Reference = $"ORD-{order.Id:D6}";
        await _orders.SaveChangesAsync();

        return ToDto(order);
    }

    public async Task<OrdersDto?> UpdateAsync(int id, UpdateOrdersDto dto)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order is null) return null;

        var client = await _clients.GetByIdAsync(dto.ClientId);

        if (client is null)
        {
            throw new BadRequestException($"There is no client with id {dto.ClientId}");
        }

        var warehouse = await _warehouses.GetByIdAsync(dto.WarehouseId);
        if (warehouse is null)
        {
            throw new BadRequestException($"There is no warehouse with id {dto.WarehouseId}");
        }

        if (dto.ShipToClientId != null)
        {
            var shipToClient = await _clients.GetByIdAsync(dto.ShipToClientId.Value);
            if (shipToClient is null)
            {
                throw new BadRequestException($"There is no ship to client with id {dto.ShipToClientId}");
            }
        }

        if (dto.BillToClientId != null)
        {
            var billToClient = await _clients.GetByIdAsync(dto.BillToClientId.Value);
            if (billToClient is null)
            {
                throw new BadRequestException($"There is no bill to client with id {dto.BillToClientId}");
            }
        }

        order.ClientId = dto.ClientId;
        order.RequestDate = dto.RequestDate.Value;
        order.CustomerPoNumber = dto.CustomerPoNumber;
        order.OrderStatus = dto.OrderStatus;
        order.ShippingNotes = dto.ShippingNotes;
        order.WarehouseId = dto.WarehouseId;
        order.ShipToClientId = dto.ShipToClientId;
        order.BillToClientId = dto.BillToClientId;
        order.UpdatedAt = DateTime.UtcNow;

        await _orders.SaveChangesAsync();

        return ToDto(order);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order is null) return false;

        _orders.Delete(order);
        await _orders.SaveChangesAsync();

        return true;
    }

    private static OrdersDto ToDto(Order order) => new()
    {
        Id = order.Id,
        ClientId = order.ClientId,
        OrderDate = order.OrderDate,
        RequestDate = order.RequestDate,
        Reference = order.Reference,
        CustomerPoNumber = order.CustomerPoNumber,
        OrderStatus = order.OrderStatus,
        ShippingNotes = order.ShippingNotes,
        WarehouseId = order.WarehouseId,
        ShipToClientId = order.ShipToClientId,
        BillToClientId = order.BillToClientId,
        CreatedAt = order.CreatedAt,
        UpdatedAt = order.UpdatedAt
    };
}