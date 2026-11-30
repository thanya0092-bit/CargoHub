using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;

namespace CargoHub.Api.Services;

public class ItemTypeService : IItemTypeService
{
    private readonly IRepository<ItemType> _itemTypes;

    public ItemTypeService(IRepository<ItemType> itemTypes)
    {
        _itemTypes = itemTypes;
    }

    public async Task<List<ItemTypeDto>> GetAllAsync()
    {
        var itemTypes = await _itemTypes.GetAllAsync();
        return itemTypes.Select(ToDto).ToList();
    }

    public async Task<ItemTypeDto?> GetByIdAsync(int id)
    {
        var itemType = await _itemTypes.GetByIdAsync(id);
        return itemType is null ? null : ToDto(itemType);
    }

    private static ItemTypeDto ToDto(ItemType itemType) => new()
    {
        Id = itemType.Id,
        Name = itemType.Name,
        Description = itemType.Description,
        Created_At = itemType.Created_At,
        Updated_At = itemType.Updated_At
    };
}