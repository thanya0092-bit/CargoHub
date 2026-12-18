using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Integration tests for Warehouse. Each request goes through the
/// controller, service, repository and database.
/// </summary>
public class WarehouseEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;

    public WarehouseEndpointTests(CargoHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateWarehouseDto ValidWarehouse()
    {
        return new CreateWarehouseDto
        {
            Code = "WH-TEST",
            Name = "Test Warehouse",
            Address = "Teststraat 1",
            City = "Rotterdam",
            ZipCode = "1111AA",
            Province = "Zuid-Holland",
            Country = "Netherlands",
            ContactName = "Test Contact",
            ContactPhone = "0612345678",
            ContactEmail = "warehouse@test.com"
        };
    }

    [Fact]
    public async Task Post_EmptyCode_Returns400()
    {
        var warehouse = ValidWarehouse() with { Code = "" };
        var post = await _client.PostAsJsonAsync("/api/warehouses", warehouse);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }

    [Fact]
    public async Task Post_InvalidEmail_Returns400()
    {
        var warehouse = ValidWarehouse() with { ContactEmail = "not-an-email" };
        var post = await _client.PostAsJsonAsync("/api/warehouses", warehouse);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }

    [Fact]
    public async Task Post_ZipCodeTooLong_Returns400()
    {
        var warehouse = ValidWarehouse() with { ZipCode = new string('1', 21) };
        var post = await _client.PostAsJsonAsync("/api/warehouses", warehouse);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }

    [Fact]
    public async Task Post_ValidWarehouse_Returns201AndCanBeRetrieved()
    {
        var post = await _client.PostAsJsonAsync("/api/warehouses", ValidWarehouse());

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<WarehouseDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/warehouses/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var fetched = await get.Content.ReadFromJsonAsync<WarehouseDto>();
        Assert.Equal("WH-TEST", fetched!.Code);
        Assert.Equal("Test Warehouse", fetched.Name);
        Assert.Equal("Rotterdam", fetched.City);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var get = await _client.GetAsync($"/api/warehouses/999999999");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingWarehouse_Returns200WithUpdatedData()
    {
        var post = await _client.PostAsJsonAsync("/api/warehouses", ValidWarehouse());

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<WarehouseDto>();
        Assert.NotNull(created);

        var updatedWarehouse = new UpdateWarehouseDto
        {
            Code = "WH-UPD",
            Name = "Updated Warehouse",
            Address = "Kattenlaan 5",
            City = "Amsterdam",
            ZipCode = "2222BB",
            Province = "Noord-Holland",
            Country = "Netherlands",
            ContactName = "Jolanda",
            ContactPhone = "0622222222",
            ContactEmail = "updated@test.com"
        };

        var put = await _client.PutAsJsonAsync($"/api/warehouses/{created!.Id}", updatedWarehouse);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var updated = await put.Content.ReadFromJsonAsync<WarehouseDto>();
        Assert.Equal("WH-UPD", updated!.Code);
        Assert.Equal("Updated Warehouse", updated.Name);
        Assert.Equal("Amsterdam", updated.City);
        Assert.Equal("updated@test.com", updated.ContactEmail);
    }

    [Fact]
    public async Task Put_InvalidEmail_Returns400()
    {
        var post = await _client.PostAsJsonAsync("/api/warehouses", ValidWarehouse());

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<WarehouseDto>();
        Assert.NotNull(created);

        var updatedWarehouse = new UpdateWarehouseDto
        {
            Code = "WH-UPD",
            Name = "Updated Warehouse",
            Address = "Kattenlaan 5",
            City = "Amsterdam",
            ZipCode = "2222BB",
            Province = "Noord-Holland",
            Country = "Netherlands",
            ContactName = "Jolanda",
            ContactPhone = "0622222222",
            ContactEmail = "not-an-email"
        };

        var put = await _client.PutAsJsonAsync($"/api/warehouses/{created!.Id}", updatedWarehouse);

        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingWarehouse_Returns204_then404()
    {
        var post = await _client.PostAsJsonAsync("/api/warehouses", ValidWarehouse());

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<WarehouseDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/warehouses/{created!.Id}");
        var get = await _client.GetAsync($"/api/warehouses/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404()
    {
        var delete = await _client.DeleteAsync($"/api/warehouses/999999999");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}