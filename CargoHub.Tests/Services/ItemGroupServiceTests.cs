
using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class ItemGroupServiceTests
{
    // heppy

    [Fact]
    public async Task GetAll_ReturnsAllItemGroups()
    {
        var repository = new TestRepository<ItemGroup>();
        repository.Items.Add(new ItemGroup { Id = 1, Name = "Group 1" });
        repository.Items.Add(new ItemGroup { Id = 2, Name = "Group 2" });

        var service = new ItemGroupService(repository);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Group 1", result[0].Name);
        Assert.Equal("Group 2", result[1].Name);
    }

    [Fact]
    public async Task GetAll_NoItemGroups_ReturnsEmptyList()
    {
        var repository = new TestRepository<ItemGroup>();
        var service = new ItemGroupService(repository);

        var result = await service.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetById_IdExists_ReturnsItemGroup()
    {
        var repository = new TestRepository<ItemGroup>();
        repository.Items.Add(new ItemGroup
        {
            Id = 1,
            Name = "Electronics",
            Description = "Electronic products"
        });

        var service = new ItemGroupService(repository);

        var result = await service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Electronics", result.Name);
        Assert.Equal("Electronic products", result.Description);
    }

    [Fact]
    public async Task Create_ValidData_AddsItemGroup()
    {
        var repository = new TestRepository<ItemGroup>();
        var service = new ItemGroupService(repository);

        var createDto = new CreateItemGroupDto
        {
            Name = "Electronics",
            Description = "Electronic products"
        };

        var before = DateTime.UtcNow;
        var result = await service.CreateAsync(createDto);
        var after = DateTime.UtcNow;

        Assert.NotNull(result);
        Assert.Single(repository.Items);

        Assert.Equal("Electronics", result.Name);
        Assert.Equal("Electronic products", result.Description);

        Assert.InRange(result.CreatedAt, before, after);
        Assert.InRange(result.UpdatedAt, before, after);
    }

    [Fact]
    public async Task Update_IdExists_UpdatesItemGroup()
    {
        var repository = new TestRepository<ItemGroup>();
        repository.Items.Add(new ItemGroup
        {
            Id = 1,
            Name = "Old name",
            Description = "Old description",
            CreatedAt = DateTime.UtcNow.AddDays(-5),
            UpdatedAt = DateTime.UtcNow.AddDays(-5)
        });

        var service = new ItemGroupService(repository);

        var updateDto = new UpdateItemGroupDto
        {
            Name = "Updated name",
            Description = "Updated description"
        };

        var originalCreatedAt = repository.Items[0].CreatedAt;
        var before = DateTime.UtcNow;

        var result = await service.UpdateAsync(1, updateDto);

        var after = DateTime.UtcNow;

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Updated name", result.Name);
        Assert.Equal("Updated description", result.Description);

        // CreatedAt should remain unchanged
        Assert.Equal(originalCreatedAt, result.CreatedAt);
        Assert.InRange(result.UpdatedAt, before, after);
    }

    [Fact]
    public async Task Delete_IdExists_DeletesItemGroup()
    {
        var repository = new TestRepository<ItemGroup>();
        repository.Items.Add(new ItemGroup { Id = 1, Name = "Electronics" });

        var service = new ItemGroupService(repository);

        var result = await service.DeleteAsync(1);

        Assert.True(result);
        Assert.Empty(repository.Items);
    }

    // sadge

    [Fact]
    public async Task GetById_IdDoesNotExist_ReturnsNull()
    {
        var repository = new TestRepository<ItemGroup>();
        var service = new ItemGroupService(repository);

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task Update_IdDoesNotExist_ReturnsNull()
    {
        var repository = new TestRepository<ItemGroup>();
        var service = new ItemGroupService(repository);

        var updateDto = new UpdateItemGroupDto
        {
            Name = "Updated name",
            Description = "Updated description"
        };

        var result = await service.UpdateAsync(999, updateDto);

        Assert.Null(result);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task Delete_IdDoesNotExist_ReturnsFalse()
    {
        var repository = new TestRepository<ItemGroup>();
        var service = new ItemGroupService(repository);

        var result = await service.DeleteAsync(999);

        Assert.False(result);
        Assert.Empty(repository.Items);
    }
}