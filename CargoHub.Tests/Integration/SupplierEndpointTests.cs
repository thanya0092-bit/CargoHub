using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;


public class SupplierEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;

    public SupplierEndpointTests(CargoHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateSupplierDto ValidSupplier()
    {
        CreateSupplierDto validSupplier = new CreateSupplierDto
        {
            Name = "Casis en Co",
            Address = "Dierenstraat",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Utrecht",
            Country = "Belgium",
            ContactName = "Henk",
            PhoneNumber = "1111111111",
            Reference = "Fanta"
        };

        return validSupplier;
    }



    [Fact]
    public async Task Post_EmptyName_Returns400()
    {
        // arrange
        var supplier = ValidSupplier() with { Name = "" };

        // act 
        var response = await _client.PostAsJsonAsync("/api/suppliers", supplier);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

    }



    [Fact]
    public async Task Post_ValidSupplier_Returns201AndCanBeRetrieved()
    {
        // act: create the supplier
        var post = await _client.PostAsJsonAsync("/api/suppliers", ValidSupplier()); // converts to JSON, sends a POST and returns the response
        Assert.Equal(HttpStatusCode.Created, post.StatusCode); // check the POST before using its response
        var created = await post.Content.ReadFromJsonAsync<SupplierDto>(); // converts the JSON body to a C# object

        // act: retrieve the supplier
        var get = await _client.GetAsync($"/api/suppliers/{created!.Id}"); // status code + body

        // assert
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var retrieved = await get.Content.ReadFromJsonAsync<SupplierDto>();
        Assert.Equal("Casis en Co", retrieved!.Name);
        Assert.StartsWith("SUP-", retrieved.Code);
    }

    [Fact]
    public async Task Post_ZipCodeTooLong_Returns400()
    {
        // arrange
        var supplier = ValidSupplier() with { ZipCode = "1111111111111" }; // copies the valid supplier but changes the zip code

        // act
        var response = await _client.PostAsJsonAsync("/api/suppliers", supplier);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        // act
        var response = await _client.GetAsync("/api/suppliers/99999");

        // assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingSupplier_Returns200WithUpdatedData()
    {
        // arrange
        var post = await _client.PostAsJsonAsync("/api/suppliers", ValidSupplier());
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<SupplierDto>();


        var updatedSupplier = new UpdateSupplierDto
        {
            Name = "UpdatedCasis",
            Address = "Kattenlaan 5",
            City = "Amsterdam",
            ZipCode = "2222LL",
            Province = "Noord-Holland",
            Country = "Netherlands",
            ContactName = "Jolanda",
            PhoneNumber = "2222222222",
            Reference = "Coca Cola"
        };

        // act
        var put = await _client.PutAsJsonAsync($"/api/suppliers/{created!.Id}", updatedSupplier);

        // assert
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var updated = await put.Content.ReadFromJsonAsync<SupplierDto>();
        Assert.Equal("UpdatedCasis", updated!.Name);
        Assert.Equal("Kattenlaan 5", updated.Address);
        Assert.Equal("Amsterdam", updated.City);
        Assert.Equal("2222LL", updated.ZipCode);
        Assert.Equal("Noord-Holland", updated.Province);
        Assert.Equal("Netherlands", updated.Country);
        Assert.Equal("Jolanda", updated.ContactName);
        Assert.Equal("2222222222", updated.PhoneNumber);
        Assert.Equal("Coca Cola", updated.Reference);
    }

    [Fact]
    public async Task Put_ZipCodeTooLong_Returns400()
    {
        // arrange
        var post = await _client.PostAsJsonAsync("/api/suppliers", ValidSupplier());
        Assert.Equal(HttpStatusCode.Created, post.StatusCode); // check the POST before using its response
        var created = await post.Content.ReadFromJsonAsync<SupplierDto>();

        var updatedSupplier = new UpdateSupplierDto
        {
            Name = "UpdatedCasis",
            Address = "Kattenlaan 5",
            City = "Amsterdam",
            ZipCode = "1111111111111", // wrong zip code 
            Province = "Noord-Holland",
            Country = "Netherlands",
            ContactName = "Jolanda",
            PhoneNumber = "2222222222",
            Reference = "Coca Cola"
        };

        // act
        var put = await _client.PutAsJsonAsync($"/api/suppliers/{created!.Id}", updatedSupplier);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
    }
    [Fact]
    public async Task Delete_ExistingSupplier_Returns204_then404()
    {
        // arrange
        var post = await _client.PostAsJsonAsync("/api/suppliers", ValidSupplier());
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<SupplierDto>();

        // act
        var delete = await _client.DeleteAsync($"/api/suppliers/{created!.Id}");
        var get = await _client.GetAsync($"/api/suppliers/{created.Id}");

        // assert
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404()
    {
        // act
        var delete = await _client.DeleteAsync("/api/suppliers/99999");

        // assert
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
