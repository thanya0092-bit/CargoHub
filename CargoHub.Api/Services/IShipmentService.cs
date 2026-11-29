using CargoHub.Api.Dtos;

namespace CargoHub.Api.Services;

public interface IShipmentService
{
    Task<List<ShipmentDto>> GetAllAsync();
    Task<ShipmentDto?> GetByIdAsync(int id);
    Task<ShipmentDto> CreateAsync(CreateShipmentDto shipmentDto);
    Task<ShipmentDto?> UpdateAsync(int id, UpdateShipmentDto shipmentDto);
    Task<bool> DeleteAsync(int id);
}
