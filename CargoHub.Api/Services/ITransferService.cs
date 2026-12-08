using CargoHub.Api.Dtos;

namespace CargoHub.Api.Services;

public interface ITransferService
{
    Task<List<TransferDto>> GetAllAsync();
    Task<TransferDto?> GetByIdAsync(int id);
}