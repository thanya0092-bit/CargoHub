using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class SupplierServiceTests
{

    [Fact]
    public async Task GetAll_ReturnsAllSupplier()
    {
        // Arrange
        var repository = new TestRepository<Supplier>();
        repository.Items.Add(new Supplier { Id = 1 });
        repository.Items.Add(new Supplier { Id = 2 });

        var service = new SupplierService(repository);

        // Act
        var result = await service.GetAllAsync();

        // Assert

        Assert.Equal(2, result.Count);
        
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsAssociatedSupplier()
    {

        // Arrange
        var repository = new TestRepository<Supplier>();
        repository.Items.Add(new Supplier { Id = 1 });
        repository.Items.Add(new Supplier { Id = 2 });
        repository.Items.Add(new Supplier { Id = 3 });
        repository.Items.Add(new Supplier { Id = 4 });

        var service = new SupplierService(repository);

        // Act
        var result = await service.GetByIdAsync(4);

        // Assert
        Assert.Equal(4, result.Id);

    }

    [Fact]
    public async Task GetByIdNotExcistingAsync_ReturnsNull()
    {

        // Arrange
        var repository = new TestRepository<Supplier>();
        repository.Items.Add(new Supplier { Id = 1 });

        var service = new SupplierService(repository);

        // Act
        var result = await service.GetByIdAsync(4);

        // Assert

        Assert.Null(result);

    }

    [Fact]
    public async Task CreateAsync_ReturnsNewSupplier()
    {

        // Arrange
        var repository = new TestRepository<Supplier>();
        CreateSupplierDto newSupplier = new()
        {
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            PhoneNumber = "0612345678",
            Reference = "Camping"

        };

        var service = new SupplierService(repository);

        // Act
        var result = await service.CreateAsync(newSupplier);

        // Assert
        Assert.Single(repository.Items);
        Assert.Equal("AH", repository.Items[0].Name);
        Assert.Equal("AH", result.Name);
        Assert.Equal("SUP-000000", result.Code);

    }

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedSupplier()
    {

        // Arrange
        var repository = new TestRepository<Supplier>();

        repository.Items.Add(new Supplier
        {
            Id = 1,
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            PhoneNumber = "0612345678",
            Reference = "Camping"

        });

        var service = new SupplierService(repository);

        // Act
        UpdateSupplierDto updatedSupplier = new()
        {
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Jos",
            PhoneNumber = "0612345678",
            Reference = "Camping"

        };
        var result = await service.UpdateAsync(1, updatedSupplier);

        // Assert
        Assert.Equal("Jos", result.ContactName);
        Assert.Equal("Jos", repository.Items[0].ContactName);

    }

    [Fact]
    public async Task UpdateWithNonExcistingIdAsync_ReturnsNull()
    {
        // Arrange
        var repository = new TestRepository<Supplier>();

        repository.Items.Add(new Supplier
        {
            Id = 1,
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            PhoneNumber = "0612345678",
            Reference = "Camping"

        });

        var service = new SupplierService(repository);

        // Act
        UpdateSupplierDto updatedSupplier = new()
        {
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            PhoneNumber = "0612345678",
            Reference = "Camping"

        };
        var result = await service.UpdateAsync(5, updatedSupplier);

        // Assert
        Assert.Null(result);

    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue()
    {
        // Arrange
        var repository = new TestRepository<Supplier>();

        repository.Items.Add(new Supplier
        {
            Id = 1,
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            PhoneNumber = "0612345678",
            Reference = "Camping"

        });

        var service = new SupplierService(repository);

        // Act
        var result = await service.DeleteAsync(1);

        // Assert
        Assert.Empty(repository.Items);
        Assert.True(result);

    }

    [Fact]
    public async Task DeleteNonExcistingSupplierAsync_ReturnsFalse()
    {
        // Arrange
        var repository = new TestRepository<Supplier>();

        repository.Items.Add(new Supplier
        {
            Id = 1,
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            PhoneNumber = "0612345678",
            Reference = "Camping"

        });

        var service = new SupplierService(repository);

        // Act
        var result = await service.DeleteAsync(5);

        // Assert
        Assert.Single(repository.Items);
        Assert.False(result);

    }

}