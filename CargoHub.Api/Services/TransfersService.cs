using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;
using CargoHub.Api.Exceptions;

namespace CargoHub.Api.Services;

public class TransferService : ITransferService
{
    private readonly IRepository<Transfer> _transfers;
    private readonly IRepository<Location> _locations;

    public TransferService(IRepository<Transfer> transfers, IRepository<Location> locations)
    {
        _transfers = transfers;
        _locations = locations;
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

    public async Task<TransferDto> CreateAsync(CreateTransferDto dto)
    {
        if (dto.FromLocationId == dto.ToLocationId)
        {
            throw new BadRequestException("FromLocationId and ToLocationId must be different");
        }

        var fromLocation = await _locations.GetByIdAsync(dto.FromLocationId);
        if (fromLocation is null)
        {
            throw new BadRequestException($"There is no location with id {dto.FromLocationId}");
        }

        var toLocation = await _locations.GetByIdAsync(dto.ToLocationId);
        if (toLocation is null)
        {
            throw new BadRequestException($"There is no location with id {dto.ToLocationId}");
        }

        var now = DateTime.UtcNow;
        var transfer = new Transfer
        {
            Reference = dto.Reference,
            FromLocationId = dto.FromLocationId,
            ToLocationId = dto.ToLocationId,
            TransferStatus = dto.TransferStatus,
            CreatedAt = now,
            UpdatedAt = now
        };

        _transfers.Add(transfer);
        await _transfers.SaveChangesAsync();

        return ToDto(transfer);
    }

    public async Task<TransferDto?> UpdateAsync(int id, UpdateTransferDto dto)
    {
        var transfer = await _transfers.GetByIdAsync(id);
        if (transfer is null) return null;

        if (dto.FromLocationId == dto.ToLocationId)
        {
            throw new BadRequestException("FromLocationId and ToLocationId must be different");
        }

        var fromLocation = await _locations.GetByIdAsync(dto.FromLocationId);
        if (fromLocation is null)
        {
            throw new BadRequestException($"There is no location with id {dto.FromLocationId}");
        }

        var toLocation = await _locations.GetByIdAsync(dto.ToLocationId);
        if (toLocation is null)
        {
            throw new BadRequestException($"There is no location with id {dto.ToLocationId}");
        }

        transfer.Reference = dto.Reference;
        transfer.FromLocationId = dto.FromLocationId;
        transfer.ToLocationId = dto.ToLocationId;
        transfer.TransferStatus = dto.TransferStatus;
        transfer.UpdatedAt = DateTime.UtcNow;

        _transfers.Update(transfer);
        await _transfers.SaveChangesAsync();

        return ToDto(transfer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var transfer = await _transfers.GetByIdAsync(id);
        if (transfer is null) return false;

        _transfers.Delete(transfer);
        await _transfers.SaveChangesAsync();

        return true;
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