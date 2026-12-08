using CargoHub.Api.Dtos;
using CargoHub.Api.Models;

namespace CargoHub.Api.Services;

public interface IShipmentItemService
{
    Task<List<ShipmentItemDto>> GetAllAsync();
    Task<ShipmentItemDto?> GetByIdAsync(int id);
    Task<List<ShipmentItemDto>> GetByShipmentIdAsync(int shipmentId);
    Task<ShipmentItemDto> CreateAsync(CreateShipmentItemDto dto);
    Task<ShipmentItemDto?> UpdateAsync(int id, UpdateShipmentItemDto dto);
    Task<bool> DeleteAsync(int id);
}