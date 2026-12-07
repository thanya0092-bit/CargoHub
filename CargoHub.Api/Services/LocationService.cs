using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;

namespace CargoHub.Api.Services;

public class LocationService : ILocationService
{
    private readonly IRepository<Location> _locations;
    private readonly IRepository<Warehouse> _warehouses;

    public LocationService(IRepository<Location> locations, IRepository<Warehouse> warehouses)
    {
        _locations = locations;
        _warehouses = warehouses;
    }

    public async Task<List<LocationDto>> GetAllAsync()
    {
        var locations = await _locations.GetAllAsync();
        return locations.Select(ToDto).ToList();
    }

    public async Task<LocationDto?> GetByIdAsync(int id)
    {
        var location = await _locations.GetByIdAsync(id);
        return location is null ? null : ToDto(location);
    }

    public async Task<LocationDto> CreateAsync(CreateLocationDto dto)
    {
        var warehouse = await _warehouses.GetByIdAsync(dto.WarehouseId);
        if (warehouse is null)
        {
            throw new BadRequestException($"There is no warehouse with id {dto.WarehouseId}");
        }
        var existing = await _locations.FindAsync(l => l.Code == dto.Code);
        if (existing.Any())
        {
            throw new ConflictException($"Location code {dto.Code} already exists");
        }
        var location = new Location
        {
            WarehouseId = dto.WarehouseId,
            Code = dto.Code,
            Name = dto.Name,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _locations.Add(location);
        await _locations.SaveChangesAsync();

        return ToDto(location);
    }

    public async Task<LocationDto?> UpdateAsync(int id, UpdateLocationDto dto)
    {
        var location = await _locations.GetByIdAsync(id);
        if (location is null) return null;

        var warehouse = await _warehouses.GetByIdAsync(dto.WarehouseId);
        if (warehouse is null)
        {
            throw new BadRequestException($"There is no warehouse with id {dto.WarehouseId}");
        }
        var existing = await _locations.FindAsync(l => l.Code == dto.Code);
        if (existing.Any())
        {
            throw new ConflictException($"Location code {dto.Code} already exists");
        }

        location.Code = dto.Code;
        location.Name = dto.Name;
        location.UpdatedAt = DateTime.UtcNow;

        _locations.Update(location);
        await _locations.SaveChangesAsync();
        
        return ToDto(location);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var location = await _locations.GetByIdAsync(id);
        if (location is null) return false;

        _locations.Delete(location);
        await _locations.SaveChangesAsync();

        return true;
    }

    private static LocationDto ToDto(Location location) => new()
    {
        Id = location.Id,
        WarehouseId = location.WarehouseId,
        Code = location.Code,
        Name = location.Name,
        CreatedAt = location.CreatedAt,
        UpdatedAt = location.UpdatedAt
    };
}
