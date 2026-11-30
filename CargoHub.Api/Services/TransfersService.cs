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
        From_Location_Id = transfer.From_Location_Id,
        To_Location_Id = transfer.To_Location_Id,
        Transfer_Status = transfer.Transfer_Status,
        Created_At = transfer.Created_At,
        Updated_At = transfer.Updated_At
    };
}