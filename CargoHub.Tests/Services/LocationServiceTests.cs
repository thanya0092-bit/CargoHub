using CargoHub.Api.Dtos;
using CargoHub.Api.Exceptions;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class LocationServiceTests
{
    //Happy flows
    [Fact]
    public async Task GetAll_ReturnsAllLocations()
    {
        var repository = new TestRepository<Location>();
        repository.Items.Add(new Location { Id = 1 });
        repository.Items.Add(new Location { Id = 2 });
        var service = new LocationService(repository, new TestRepository<Warehouse>());

        var result = await service.GetAllAsync();
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetById_IdExists_ReturnsLocation()
    {
        var repository = new TestRepository<Location>();
        repository.Items.Add(new Location { Id = 1 });
        var service = new LocationService(repository, new TestRepository<Warehouse>());

        var result = await service.GetByIdAsync(1);
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task Create_ValidData_AddsLocation()
    {
        var repository = new TestRepository<Location>();
        var repositoryW = new TestRepository<Warehouse>();
        repositoryW.Items.Add(new Warehouse { Id = 1});
        var service = new LocationService(repository, repositoryW);
        var createDto = new CreateLocationDto
        {
            WarehouseId = 1,
            Code = "LOC-000001",
            Name = "Location 1",
        } ;

        
        var before = DateTime.UtcNow;
        var result = await service.CreateAsync(createDto);
        var after = DateTime.UtcNow;
        Assert.NotNull(result);
        Assert.Single(repository.Items);
        Assert.Equal(1, result.WarehouseId);
        Assert.Equal("LOC-000001", repository.Items[0].Code);
        Assert.Equal("Location 1", repository.Items[0].Name);
        Assert.InRange(repository.Items[0].CreatedAt, before, after);
        Assert.InRange(repository.Items[0].UpdatedAt, before, after);
    }

    [Fact]
    public async Task Update_ValidData_ChangesCodeAndName()
    {
        var repository = new TestRepository<Location>();
        var created = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var repositoryW = new TestRepository<Warehouse>();
        repositoryW.Items.Add(new Warehouse { Id = 1, });
        repository.Items.Add(new Location
        {
            Id = 1,
            WarehouseId = 1,
            Code = "LOC-000001",
            Name = "Location 1",
            CreatedAt = created,
            UpdatedAt = created
        });
        var service = new LocationService(repository, repositoryW);
        var updateDto = new UpdateLocationDto
        {
            WarehouseId = 1,
            Code = "LOC-000002",
            Name = "Location 2",
        } ;

        var before = DateTime.UtcNow;
        var result = await service.UpdateAsync(1, updateDto);
        var after = DateTime.UtcNow;
        Assert.NotNull(result);
        Assert.Single(repository.Items);
        Assert.Equal(1, result.WarehouseId);
        Assert.Equal("LOC-000002", repository.Items[0].Code);
        Assert.Equal("Location 2", repository.Items[0].Name);
        Assert.Equal(created, repository.Items[0].CreatedAt); 
        Assert.InRange(repository.Items[0].UpdatedAt, before, after);
    }

    [Fact]
    public async Task Delete_IdExists_RemovesLocation()
    {
        var repository = new TestRepository<Location>();
        repository.Items.Add(new Location { Id = 1 });
        var service = new LocationService(repository, new TestRepository<Warehouse>());

        var result = await service.DeleteAsync(1);
        Assert.True(result);
        Assert.Empty(repository.Items);
    }

    //Alternative flows
    [Fact]
    public async Task GetById_IdDoesNotExist_ReturnsNull()
    {
        var repository = new TestRepository<Location>();
        repository.Items.Add(new Location { Id = 1 });
        var service = new LocationService(repository, new TestRepository<Warehouse>());

        var result = await service.GetByIdAsync(2);
        Assert.Null(result);
    }

    [Fact]
    public async Task Create_WarehouseDoesNotExist_NotSaved()
    {
        var repository = new TestRepository<Location>();
        var repositoryW = new TestRepository<Warehouse>();
        repositoryW.Items.Add(new Warehouse { Id = 1});
        var service = new LocationService(repository, repositoryW);
        var createDto = new CreateLocationDto
        {
            WarehouseId = 2,
            Code = "LOC-000001",
            Name = "Location 1",
        } ;

        await Assert.ThrowsAsync<BadRequestException>(
        () => service.CreateAsync(createDto));
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task Create_CodeAlreadyExists_ReturnsConflict()
    {
        var repository = new TestRepository<Location>();
        repository.Items.Add(new Location { Id = 1, Code = "LOC-000001" });
        var repositoryW = new TestRepository<Warehouse>();
        repositoryW.Items.Add(new Warehouse { Id = 1});
        var service = new LocationService(repository, repositoryW);
        var createDto = new CreateLocationDto
        {
            WarehouseId = 1,
            Code = "LOC-000001",
            Name = "Location 2",
        } ;

        await Assert.ThrowsAsync<ConflictException>(
        () => service.CreateAsync(createDto));
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task Update_IdDoesNotExist_ReturnsNotFound()
    {
        var repository = new TestRepository<Location>();
        var service = new LocationService(repository, new TestRepository<Warehouse>());

        var result = await service.UpdateAsync(1, new UpdateLocationDto { Code = "LOC-000002", Name = "Location 2" });
        Assert.Null(result);
    }

    [Fact]
    public async Task Update_WarehouseDoesNotExist_NotSaved()
    {
        var repository = new TestRepository<Location>();
        repository.Items.Add(new Location { Id = 1, WarehouseId = 1, Code = "LOC-000001", Name = "Location 1" });
        var repositoryW = new TestRepository<Warehouse>();
        repositoryW.Items.Add(new Warehouse { Id = 1});
        var service = new LocationService(repository, repositoryW);
        var updateDto = new UpdateLocationDto
        {
            WarehouseId = 2,
            Code = "LOC-000002",
            Name = "Location 2",
        } ;

        await Assert.ThrowsAsync<BadRequestException>(
        () => service.UpdateAsync(1, updateDto));
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task Delete_IdDoesNotExist_ReturnsFalse()
    {
        var repository = new TestRepository<Location>();
        var service = new LocationService(repository, new TestRepository<Warehouse>());

        var result = await service.DeleteAsync(1);
        Assert.False(result);
    }
}