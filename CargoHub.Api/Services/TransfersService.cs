using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;

namespace CargoHub.Api.Services;

public class TransferService : ITransferService
{
    private readonly IRepository<Transfer> _transfers;

    public TransferService(IRepository<Transfer> transfers)
    {
        _transfers = transfers;
    }

    public async Task<List<TransferDto>> GetAllAsync()
    {
        var transfers = await _transfers.GetAllAsync();
        return transfers.Select(ToDto).ToList();
    }

    public async Task<TransferDto?> GetByIdAsync(int id)
    {
        var transfer = await _transfers.GetByIdAsync(id);
        return transfer is null ? null : ToDto(transfer);
    }

    private static TransferDto ToDto(Transfer transfer) => new()
    {
        Id = transfer.Id,
        Reference = transfer.Reference,
        FromLocationId = transfer.FromLocationId,
        ToLocationId = transfer.ToLocationId,
        TransferStatus = transfer.TransferStatus,
        CreatedAt = transfer.CreatedAt,
        UpdatedAt = transfer.UpdatedAt
    };
}