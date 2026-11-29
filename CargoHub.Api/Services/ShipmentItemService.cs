using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;

namespace CargoHub.Api.Services;

public class ShipmentItemService : IShipmentItemService
{
    private readonly IRepository<ShipmentItem> _shipmentItems;

    public ShipmentItemService(IRepository<ShipmentItem> shipmentItems)
    {
        _shipmentItems = shipmentItems;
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

    public async Task<ShipmentItemDto> CreateAsync(CreateShipmentItemDto dto)
    {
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