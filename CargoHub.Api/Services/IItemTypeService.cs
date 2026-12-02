using CargoHub.Api.Dtos;

namespace CargoHub.Api.Services;

public interface IItemTypeService
{
    Task<List<ItemTypeDto>> GetAllAsync();
    Task<ItemTypeDto?> GetByIdAsync(int id);
}