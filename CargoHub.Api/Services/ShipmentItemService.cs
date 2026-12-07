using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CargoHub.Api.Services;

public class ShipmentItemService : IShipmentItemService
{
    private readonly IRepository<ShipmentItem> _shipmentItems;
    private readonly IRepository<Shipment> _shipments;
    private readonly IRepository<Item> _items;


    public ShipmentItemService(IRepository<ShipmentItem> shipmentItems, IRepository<Shipment> shipments, IRepository<Item> items)
    {
        _shipmentItems = shipmentItems;
        _shipments = shipments;
        _items = items;
    }

    public async Task<List<ShipmentItemDto>> GetAllAsync()
    {
        var shipmentItems = await _shipmentItems.GetAllAsync();
        return shipmentItems.Select(ToDto).ToList();
    }

    public async Task<ShipmentItemDto?> GetByIdAsync(int id)
    {
        var shipmentItem = await _shipmentItems.GetByIdAsync(id);
        return shipmentItem is null ? null : ToDto(shipmentItem);
    }

    public async Task<List<ShipmentItemDto>> GetByShipmentIdAsync(int shipmentId)
    {
        var shipment = await _shipments.GetByIdAsync(shipmentId);
        if (shipment is null)
        {
            throw new NotFoundException($"There is no shipment with id {shipmentId}");
        }
        var shipmentItems = await _shipmentItems.FindAsync(si => si.ShipmentId == shipmentId);
        return shipmentItems.Select(ToDto).ToList();
    }

    public async Task<ShipmentItemDto> CreateAsync(CreateShipmentItemDto dto)
    {
        var shipment = await _shipments.GetByIdAsync(dto.ShipmentId);
        if (shipment is null)
        {
            throw new BadRequestException($"There is no shipment with id {dto.ShipmentId}");
        }
        var item = await _items.GetByIdAsync(dto.ItemId);
        if (item is null)
        {
            throw new BadRequestException($"There is no item with id {dto.ItemId}");
        }
        if (dto.Amount <= 0)
        {
            throw new BadRequestException($"Amount must be greater than 0");
        }
        var shipmentItem = new ShipmentItem
        {
            ShipmentId = dto.ShipmentId,
            ItemId = dto.ItemId,
            Amount = dto.Amount
        };

        _shipmentItems.Add(shipmentItem);
        await _shipmentItems.SaveChangesAsync();

        return ToDto(shipmentItem);
    }

    public async Task<ShipmentItemDto?> UpdateAsync(int id, UpdateShipmentItemDto dto)
    {
        var shipmentItem = await _shipmentItems.GetByIdAsync(id);
        if (shipmentItem is null) return null;
        var shipment = await _shipments.GetByIdAsync(dto.ShipmentId);
        if (shipment is null)
        {
            throw new BadRequestException($"There is no shipment with id {dto.ShipmentId}");
        }
        var item = await _items.GetByIdAsync(dto.ItemId);
        if (item is null)
        {
            throw new BadRequestException($"There is no item with id {dto.ItemId}");
        }
        if (dto.Amount <= 0)
        {
            throw new BadRequestException($"Amount must be greater than 0");
        }
        shipmentItem.ShipmentId = dto.ShipmentId;
        shipmentItem.ItemId = dto.ItemId;
        shipmentItem.Amount = dto.Amount;

        _shipmentItems.Update(shipmentItem);
        await _shipmentItems.SaveChangesAsync();

        return ToDto(shipmentItem);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var shipmentItem = await _shipmentItems.GetByIdAsync(id);
        if (shipmentItem is null) return false;

        _shipmentItems.Delete(shipmentItem);
        await _shipmentItems.SaveChangesAsync();

        return true;
    }

    private static ShipmentItemDto ToDto(ShipmentItem shipmentItem) => new()
    {
        Id = shipmentItem.Id,
        ShipmentId = shipmentItem.ShipmentId,
        ItemId = shipmentItem.ItemId,
        Amount = shipmentItem.Amount
    };
}