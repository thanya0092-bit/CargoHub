using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Services;
using CargoHub.Tests.Fakes;

namespace CargoHub.Tests.Services;

public class ClientServiceTests
{

    [Fact]
    public async Task GetAll_ReturnsAllClients()
    {
        // Arrange
        var repository = new TestRepository<Client>();
        repository.Items.Add(new Client { Id = 1 });
        repository.Items.Add(new Client { Id = 2 });

        var service = new ClientService(repository);

        // Act
        var result = await service.GetAllAsync();

        // Assert

        Assert.Equal(2, result.Count);
        
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsAssociatedClient()
    {

        // Arrange
        var repository = new TestRepository<Client>();
        repository.Items.Add(new Client { Id = 1 });
        repository.Items.Add(new Client { Id = 2 });
        repository.Items.Add(new Client { Id = 3 });
        repository.Items.Add(new Client { Id = 4 });

        var service = new ClientService(repository);

        // Act
        var result = await service.GetByIdAsync(4);

        // Assert
        Assert.Equal(4, result.Id);

    }

    [Fact]
    public async Task GetByIdNotExcistingAsync_ReturnsNull()
    {

        // Arrange
        var repository = new TestRepository<Client>();
        repository.Items.Add(new Client { Id = 1 });

        var service = new ClientService(repository);

        // Act
        var result = await service.GetByIdAsync(4);

        // Assert

        Assert.Null(result);

    }

    [Fact]
    public async Task CreateAsync_ReturnsNewClient()
    {

        // Arrange
        var repository = new TestRepository<Client>();
        CreateClientDto newClient = new()
        {
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            ContactPhone = "0612345678",
            ContactEmail = "11@gmail.com",

        };

        var service = new ClientService(repository);

        // Act
        var result = await service.CreateAsync(newClient);

        // Assert
        Assert.Single(repository.Items);
        Assert.Equal("AH", repository.Items[0].Name);
        Assert.Equal("AH", result.Name);

    }

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedClient()
    {

        // Arrange
        var repository = new TestRepository<Client>();

        repository.Items.Add(new Client
        {
            Id = 1,
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            ContactPhone = "0612345678",
            ContactEmail = "11@gmail.com",
        });

        var service = new ClientService(repository);

        // Act
        UpdateClientDto updatedClient = new()
        {
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Jos",
            ContactPhone = "0612345678",
            ContactEmail = "11@gmail.com",

        };
        var result = await service.UpdateAsync(1, updatedClient);

        // Assert
        Assert.Equal("Jos", result.ContactName);
        Assert.Equal("Jos", repository.Items[0].ContactName);

    }

    [Fact]
    public async Task UpdateWithNonExcistingIdAsync_ReturnsNull()
    {
        // Arrange
        var repository = new TestRepository<Client>();

        repository.Items.Add(new Client
        {
            Id = 1,
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            ContactPhone = "0612345678",
            ContactEmail = "11@gmail.com",
        });

        var service = new ClientService(repository);

        // Act
        UpdateClientDto updatedClient = new()
        {
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Jos",
            ContactPhone = "0612345678",
            ContactEmail = "11@gmail.com",

        };
        var result = await service.UpdateAsync(5, updatedClient);

        // Assert
        Assert.Null(result);

    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue()
    {
        // Arrange
        var repository = new TestRepository<Client>();

        repository.Items.Add(new Client
        {
            Id = 1,
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            ContactPhone = "0612345678",
            ContactEmail = "11@gmail.com",
        });

        var service = new ClientService(repository);

        // Act
        var result = await service.DeleteAsync(1);

        // Assert
        Assert.Empty(repository.Items);
        Assert.True(result);

    }

    [Fact]
    public async Task DeleteNonExcistingClientAsync_ReturnsFalse()
    {
        // Arrange
        var repository = new TestRepository<Client>();

        repository.Items.Add(new Client
        {
            Id = 1,
            Name = "AH",
            Address = "Wijnhaven 1",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Zuid-Holland",
            Country = "The Netherlands",
            ContactName = "Henk",
            ContactPhone = "0612345678",
            ContactEmail = "11@gmail.com",
        });

        var service = new ClientService(repository);

        // Act
        var result = await service.DeleteAsync(5);

        // Assert
        Assert.Single(repository.Items);
        Assert.False(result);

    }

}