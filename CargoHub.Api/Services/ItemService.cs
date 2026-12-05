
using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;

namespace CargoHub.Api.Services;

public class ItemService : IItemService
{
    private readonly IRepository<Item> _items;

    public ItemService(IRepository<Item> items)
    {
        _items = items;
    }

    public async Task<List<ItemDto>> GetAllAsync()
    {
        var items = await _items.GetAllAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<ItemDto?> GetByIdAsync(int id)
    {
        var item = await _items.GetByIdAsync(id);
        return item is null ? null : ToDto(item);
    }

    public async Task<ItemDto> CreateAsync(CreateItemDto dto)
    {
        var item = new Item
        {
            Code = dto.Code,
            Description = dto.Description,
            Barcode = dto.Barcode,
            ModelNumber = dto.ModelNumber,
            CommodityCode = dto.CommodityCode,
            UnitWeight = dto.UnitWeight,
            ItemLineId = dto.ItemLineId,
            ItemGroupId = dto.ItemGroupId,
            ItemTypeId = dto.ItemTypeId,
            MinPurchaseQty = dto.MinPurchaseQty,
            CaseSize = dto.CaseSize,
            PackagingType = dto.PackagingType,
            OrderMultiple = dto.OrderMultiple,
            SupplierId = dto.SupplierId,
            SupplierSku = dto.SupplierSku,

            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _items.Add(item);
        await _items.SaveChangesAsync();

        return ToDto(item);
    }

    public async Task<ItemDto?> UpdateAsync(int id, UpdateItemDto dto)
    {
        var item = await _items.GetByIdAsync(id);

        if (item is null)
            return null;

        item.Code = dto.Code;
        item.Description = dto.Description;
        item.Barcode = dto.Barcode;
        item.ModelNumber = dto.ModelNumber;
        item.CommodityCode = dto.CommodityCode;
        item.UnitWeight = dto.UnitWeight;
        item.MinPurchaseQty = dto.MinPurchaseQty;
        item.CaseSize = dto.CaseSize;
        item.PackagingType = dto.PackagingType;
        item.OrderMultiple = dto.OrderMultiple;
        item.SupplierSku = dto.SupplierSku;

        item.ItemLineId = dto.ItemLineId;
        item.ItemGroupId = dto.ItemGroupId;
        item.ItemTypeId = dto.ItemTypeId;
        item.SupplierId = dto.SupplierId;

        item.UpdatedAt = DateTime.UtcNow;

        _items.Update(item);
        await _items.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _items.GetByIdAsync(id);

        if (item is null)
            return false;

        _items.Delete(item);
        await _items.SaveChangesAsync();

        return true;
    }

    private static ItemDto ToDto(Item item) => new()
    {
        Id = item.Id,
        Code = item.Code,
        Description = item.Description,
        Barcode = item.Barcode,
        ModelNumber = item.ModelNumber,
        CommodityCode = item.CommodityCode,
        UnitWeight = item.UnitWeight,
        MinPurchaseQty = item.MinPurchaseQty,
        CaseSize = item.CaseSize,
        PackagingType = item.PackagingType,
        OrderMultiple = item.OrderMultiple,
        SupplierSku = item.SupplierSku,
        CreatedAt = item.CreatedAt,
        UpdatedAt = item.UpdatedAt,
        ItemLineId = item.ItemLineId,
        ItemGroupId = item.ItemGroupId,
        ItemTypeId = item.ItemTypeId,
        SupplierId = item.SupplierId
    };
}