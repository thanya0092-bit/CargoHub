using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;
using CargoHub.Api.Exceptions;

namespace CargoHub.Api.Services;

public class ItemLineService : IItemLineService
{
    private readonly IRepository<ItemLine> _itemLines;

    public ItemLineService(IRepository<ItemLine> itemLines)
    {
        _itemLines = itemLines;
    }

    public async Task<List<ItemLineDto>> GetAllAsync()
    {
        var itemLines = await _itemLines.GetAllAsync();
        return itemLines.Select(ToDto).ToList();
    }

    public async Task<ItemLineDto?> GetByIdAsync(int id)
    {
        var itemLine = await _itemLines.GetByIdAsync(id);
        return itemLine is null ? null : ToDto(itemLine);
    }

    public async Task<ItemLineDto> CreateAsync(CreateItemLineDto dto)
    {
        var itemLine = new ItemLine
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _itemLines.Add(itemLine);
        await _itemLines.SaveChangesAsync();

        return ToDto(itemLine);
    }

    public async Task<ItemLineDto?> UpdateAsync(int id, UpdateItemLineDto dto)
    {
        var itemLine = await _itemLines.GetByIdAsync(id);

        if (itemLine is null)
            return null;

        itemLine.Name = dto.Name;
        itemLine.Description = dto.Description;

        itemLine.UpdatedAt = DateTime.UtcNow;

        _itemLines.Update(itemLine);
        await _itemLines.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var itemLine = await _itemLines.GetByIdAsync(id);

        if (itemLine is null)
            return false;

        _itemLines.Delete(itemLine);
        await _itemLines.SaveChangesAsync();

        return true;
    }

    private static ItemLineDto ToDto(ItemLine itemLine) => new()
    {
        Id = itemLine.Id,
        Name = itemLine.Name,
        Description = itemLine.Description,
        CreatedAt = itemLine.CreatedAt,
        UpdatedAt = itemLine.UpdatedAt
    };
}