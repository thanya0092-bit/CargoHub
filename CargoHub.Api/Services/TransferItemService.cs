using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;
using CargoHub.Api.Exceptions;

namespace CargoHub.Api.Services;

public class TransferItemService : ITransferItemService
{
    private readonly IRepository<TransferItem> _transferItems;
    private readonly IRepository<Transfer> _transfers;
    private readonly IRepository<Item> _items;

    public TransferItemService(
        IRepository<TransferItem> transferItems,
        IRepository<Transfer> transfers,
        IRepository<Item> items)
    {
        _transferItems = transferItems;
        _transfers = transfers;
        _items = items;
    }

    public async Task<List<TransferItemDto>> GetAllAsync()
    {
        var transferItems = await _transferItems.GetAllAsync();
        return transferItems.Select(ToDto).ToList();
    }

    public async Task<TransferItemDto?> GetByIdAsync(int id)
    {
        var transferItem = await _transferItems.GetByIdAsync(id);
        return transferItem is null ? null : ToDto(transferItem);
    }

    public async Task<TransferItemDto> CreateAsync(CreateTransferItemDto dto)
    {
        var transfer = await _transfers.GetByIdAsync(dto.TransferId);
        if (transfer is null)
        {
            throw new BadRequestException($"There is no transfer with id {dto.TransferId}");
        }

        var item = await _items.GetByIdAsync(dto.ItemId);
        if (item is null)
        {
            throw new BadRequestException($"There is no item with id {dto.ItemId}");
        }

        var transferItem = new TransferItem
        {
            TransferId = dto.TransferId,
            ItemId = dto.ItemId,
            Amount = dto.Amount
        };

        _transferItems.Add(transferItem);
        await _transferItems.SaveChangesAsync();

        return ToDto(transferItem);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var transferItem = await _transferItems.GetByIdAsync(id);
        if (transferItem is null) return false;

        _transferItems.Delete(transferItem);
        await _transferItems.SaveChangesAsync();

        return true;
    }

    private static TransferItemDto ToDto(TransferItem transferItem) => new()
    {
        Id = transferItem.Id,
        TransferId = transferItem.TransferId,
        ItemId = transferItem.ItemId,
        Amount = transferItem.Amount
    };
}