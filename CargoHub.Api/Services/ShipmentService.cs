using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;

namespace CargoHub.Api.Services;

public class ShipmentService : IShipmentService
{
    private readonly IRepository<Shipment> _shipments;
    private readonly IRepository<Order> _orders;

    public ShipmentService(IRepository<Shipment> shipments, IRepository<Order> orders)
    {
        _shipments = shipments;
        _orders = orders;
    }

    public async Task<List<ShipmentDto>> GetAllAsync()
    {
        var shipments = await _shipments.GetAllAsync();
        return shipments.Select(ToDto).ToList();
    }

    public async Task<ShipmentDto?> GetByIdAsync(int id)
    {
        var shipment = await _shipments.GetByIdAsync(id);
        return shipment is null ? null : ToDto(shipment);
    }

    public async Task<ShipmentDto> CreateAsync(CreateShipmentDto dto)
    {
        var order = await _orders.GetByIdAsync(dto.OrderId);
        if (order is null)
        {
            throw new BadRequestException($"There is no order with id {dto.OrderId}");
        }
        var shipment = new Shipment
        {
            OrderId = dto.OrderId,
            Reference = dto.Reference,
            ShipmentDate = dto.ShipmentDate,
            ShipmentType = dto.ShipmentType,
            ShipmentStatus = dto.ShipmentStatus,
            CarrierName = dto.CarrierName,
            ShippingMethod = dto.ShippingMethod,
            PaymentType = dto.PaymentType,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _shipments.Add(shipment);
        await _shipments.SaveChangesAsync();

        return ToDto(shipment);
    }

    public async Task<ShipmentDto?> UpdateAsync(int id, UpdateShipmentDto dto)
    {
        var shipment = await _shipments.GetByIdAsync(id);
        if (shipment is null) return null;
        var order = await _orders.GetByIdAsync(dto.OrderId);
        if (order is null)
        {
            throw new BadRequestException($"There is no order with id {dto.OrderId}");
        }
        shipment.OrderId = dto.OrderId;
        shipment.Reference = dto.Reference;
        shipment.ShipmentDate = dto.ShipmentDate;
        shipment.ShipmentType = dto.ShipmentType;
        shipment.ShipmentStatus = dto.ShipmentStatus;
        shipment.CarrierName = dto.CarrierName;
        shipment.ShippingMethod = dto.ShippingMethod;
        shipment.PaymentType = dto.PaymentType;

        shipment.CreatedAt = DateTime.UtcNow;
        shipment.UpdatedAt = DateTime.UtcNow;
        _shipments.Update(shipment);
        await _shipments.SaveChangesAsync();

        return ToDto(shipment);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var shipment = await _shipments.GetByIdAsync(id);
        if (shipment is null) return false;

        _shipments.Delete(shipment);
        await _shipments.SaveChangesAsync();

        return true;
    }

    private static ShipmentDto ToDto(Shipment shipment) => new()
    {
        Id = shipment.Id,
        Reference = shipment.Reference,
        OrderId = shipment.OrderId,
        ShipmentDate = shipment.ShipmentDate,
        ShipmentType = shipment.ShipmentType,
        ShipmentStatus = shipment.ShipmentStatus,
        CarrierName = shipment.CarrierName,
        ShippingMethod = shipment.ShippingMethod,
        PaymentType = shipment.PaymentType,
        CreatedAt = shipment.CreatedAt,
        UpdatedAt = shipment.UpdatedAt
    };
}
