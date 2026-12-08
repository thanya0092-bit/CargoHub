using CargoHub.Api.Dtos;

namespace CargoHub.Api.Services;

public interface IWarehouseService
{
    Task<List<WarehouseDto>> GetAllAsync();
    Task<WarehouseDto?> GetByIdAsync(int id);
    Task<WarehouseDto> CreateAsync(CreateWarehouseDto dto);
    Task<WarehouseDto?> UpdateAsync(int id, UpdateWarehouseDto dto);
    Task<bool> DeleteAsync(int id);
}