using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;

namespace CargoHub.Api.Services;

public class InventoryService : IInventoryService
{
    private readonly IRepository<Inventory> _inventories;
    private readonly IRepository<Item> _items;
    private readonly IRepository<Location> _locations;

    public InventoryService(IRepository<Inventory> inventories, IRepository<Item> items, IRepository<Location> locations)
    {
        _inventories = inventories;
        _items = items;
        _locations = locations;
    }

    public async Task<List<InventoryDto>> GetAllAsync()
    {
        var inventories = await _inventories.GetAllAsync();
        return inventories.Select(ToDto).ToList();
    }

    public async Task<InventoryDto?> GetByIdAsync(int id)
    {
        var inventory = await _inventories.GetByIdAsync(id);
        return inventory is null ? null : ToDto(inventory);
    }

    public async Task<InventoryDto> CreateAsync(CreateInventoryDto dto)
    {
        var item = await _items.GetByIdAsync(dto.ItemId);
        if (item is null)
        {
            throw new BadRequestException($"There is no item with id {dto.ItemId}");
        }
        var location = await _locations.GetByIdAsync(dto.LocationId);
        if (location is null)
        {
            throw new BadRequestException($"There is no location with id {dto.LocationId}");
        }
        var inventory = new Inventory
        {
            ItemId = dto.ItemId,
            LocationId = dto.LocationId,
            QuantityOnHand = dto.QuantityOnHand,
            QuantityExpected = dto.QuantityExpected,
            QuantityOrdered = dto.QuantityOrdered,
            QuantityAllocated = dto.QuantityAllocated,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _inventories.Add(inventory);
        await _inventories.SaveChangesAsync();

        return ToDto(inventory);
    }

    public async Task<InventoryDto?> UpdateAsync(int id, UpdateInventoryDto dto)
    {
        var item = await _items.GetByIdAsync(dto.ItemId);
        if (item is null)
        {
            throw new BadRequestException($"There is no item with id {dto.ItemId}");
        }
        var location = await _locations.GetByIdAsync(dto.LocationId);
        if (location is null)
        {
            throw new BadRequestException($"There is no location with id {dto.LocationId}");
        }
        var inventory = await _inventories.GetByIdAsync(id);
        if (inventory is null) return null;

        inventory.ItemId = dto.ItemId;
        inventory.LocationId = dto.LocationId;
        inventory.QuantityOnHand = dto.QuantityOnHand;
        inventory.QuantityExpected = dto.QuantityExpected;
        inventory.QuantityOrdered = dto.QuantityOrdered;
        inventory.QuantityAllocated = dto.QuantityAllocated;
        inventory.UpdatedAt = DateTime.UtcNow;

        _inventories.Update(inventory);
        await _inventories.SaveChangesAsync();

        return ToDto(inventory);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var inventory = await _inventories.GetByIdAsync(id);
        if (inventory is null) return false;

        _inventories.Delete(inventory);
        await _inventories.SaveChangesAsync();

        return true;
    }

    private static InventoryDto ToDto(Inventory inventory) => new()
    {
        Id = inventory.Id,
        ItemId = inventory.ItemId,
        LocationId = inventory.LocationId,
        QuantityOnHand = inventory.QuantityOnHand,
        QuantityExpected = inventory.QuantityExpected,
        QuantityOrdered = inventory.QuantityOrdered,
        QuantityAllocated = inventory.QuantityAllocated,
        CreatedAt = inventory.CreatedAt,
        UpdatedAt = inventory.UpdatedAt
    };
}
