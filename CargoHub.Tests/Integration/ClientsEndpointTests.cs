using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Integration tests for clients. Each request goes through the
/// controller, service, repository and database.
/// </summary>
public class ClientsEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;

    public ClientsEndpointTests(CargoHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateClientDto ValidClient()
    {
        CreateClientDto validClient = new CreateClientDto
        {
            Name = "Casis",
            Address = "Dierenstraat",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Utrecht",
            Country = "Belgium",
            ContactName = "Henk",
            ContactPhone = "1111111111",
            ContactEmail = "Henk@gmail.com"
        };

        return validClient;
    }
    

    [Fact]
    public async Task Post_ValidClient_Returns201AndCanBeRetrieved()
    {
        // act: create the client
        var post = await _client.PostAsJsonAsync("/api/clients", ValidClient()); // converts to JSON, sends a POST and returns the response
        Assert.Equal(HttpStatusCode.Created, post.StatusCode); // check the POST before using its response
        var created = await post.Content.ReadFromJsonAsync<ClientDto>(); // converts the JSON body to a C# object

        // act: retrieve the client
        var get = await _client.GetAsync($"/api/clients/{created!.Id}"); // status code + body

        // assert
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var retrieved = await get.Content.ReadFromJsonAsync<ClientDto>();
        Assert.Equal("Casis", retrieved!.Name);
    }

    [Fact]
    public async Task Post_ZipCodeTooLong_Returns400()
    {
        // arrange
        var client = ValidClient() with { ZipCode = "1111111111111" }; // copies the valid client but changes the zip code

        // act
        var response = await _client.PostAsJsonAsync("/api/clients", client);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        // act
        var response = await _client.GetAsync("/api/clients/99999");

        // assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingClient_Returns200WithUpdatedData()
    {
        // arrange
        var post = await _client.PostAsJsonAsync("/api/clients", ValidClient());
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<ClientDto>();


        var updatedClient = new UpdateClientDto
        {
            Name = "UpdatedCasis",
            Address = "Kattenlaan 5",
            City = "Amsterdam",
            ZipCode = "2222LL",
            Province = "Noord-Holland",
            Country = "Netherlands",
            ContactName = "Jolanda",
            ContactPhone = "2222222222",
            ContactEmail = "Jolanda@gmail.com"
        };

        // act
        var put = await _client.PutAsJsonAsync($"/api/clients/{created!.Id}", updatedClient);

        // assert
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var updated = await put.Content.ReadFromJsonAsync<ClientDto>();
        Assert.Equal("UpdatedCasis", updated!.Name);
        Assert.Equal("Kattenlaan 5", updated.Address);
        Assert.Equal("Amsterdam", updated.City);
        Assert.Equal("2222LL", updated.ZipCode);
        Assert.Equal("Noord-Holland", updated.Province);
        Assert.Equal("Netherlands", updated.Country);
        Assert.Equal("Jolanda", updated.ContactName);
        Assert.Equal("2222222222", updated.ContactPhone);
        Assert.Equal("Jolanda@gmail.com", updated.ContactEmail);
    }

    [Fact]
    public async Task Delete_ExistingClient_Returns204_then404()
    {
        // arrange
        var post = await _client.PostAsJsonAsync("/api/clients", ValidClient());
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<ClientDto>();

        // act
        var delete = await _client.DeleteAsync($"/api/clients/{created!.Id}");
        var get = await _client.GetAsync($"/api/clients/{created.Id}");

        // assert
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }
}
