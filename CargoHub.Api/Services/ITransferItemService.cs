using CargoHub.Api.Dtos;

namespace CargoHub.Api.Services;

public interface ITransferItemService
{
    Task<List<TransferItemDto>> GetAllAsync();
    Task<TransferItemDto?> GetByIdAsync(int id);
    Task<TransferItemDto> CreateAsync(CreateTransferItemDto dto);
    Task<bool> DeleteAsync(int id);
}