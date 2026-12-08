using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;
using CargoHub.Api.Data;
using CargoHub.Api.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Integration tests for Location. Each request goes through the
/// controller, service, repository and database.
/// </summary>
public class LocationsEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;
    private readonly CargoHubApiFactory _factory;

    public LocationsEndpointTests(CargoHubApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<int> CreateWarehouseAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;

        var warehouse = new Warehouse
        {
            Code = "AAAA",
            Name = "Warehouse 1",
            City = "Rotterdam",
            ZipCode = "0000AA",
            Province = "Province",
            Country = "NL",
            ContactPhone = "11111111",
            ContactEmail = "email",
            CreatedAt = now,
            UpdatedAt = now
        };
        db.Warehouses.Add(warehouse);
        await db.SaveChangesAsync();
        return warehouse.Id;
    }

    private static CreateLocationDto ValidLocation(int warehouseId)
    {
        CreateLocationDto validLocation = new CreateLocationDto
        {
            WarehouseId = warehouseId,
            Code = $"LOC-{Guid.NewGuid():N}",
            Name = "Location 1",
        };
        return validLocation;
    }

    [Fact]
    public async Task Post_ValidLocation_Returns201AndCanBeRetrieved()
    {
        var warehouseId = await CreateWarehouseAsync();
        var location = ValidLocation(warehouseId);
        var post = await _client.PostAsJsonAsync("/api/locations", location);

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<LocationDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/locations/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var fetched = await get.Content.ReadFromJsonAsync<LocationDto>();
        Assert.Equal(location.Code, fetched!.Code);
        Assert.Equal("Location 1", fetched!.Name);
        Assert.Equal(warehouseId, fetched.WarehouseId);
    }

    [Fact]
    public async Task Post_UnknownWarehouse_Returns400()
    {
        var post = await _client.PostAsJsonAsync("/api/locations", ValidLocation(0));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.BadRequest, postBody);
        Assert.Contains("warehouse", postBody, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_DuplicateCode_Returns409()
    {
        var warehouseId = await CreateWarehouseAsync();
        var location = ValidLocation(warehouseId);
        var first = await _client.PostAsJsonAsync("/api/locations", location);
        var firstBody = await first.Content.ReadAsStringAsync();
        Assert.True(first.StatusCode == HttpStatusCode.Created, firstBody);

        var second = await _client.PostAsJsonAsync("/api/locations", location);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        var body = await second.Content.ReadAsStringAsync();
        Assert.Contains("already exists", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_CodeTooLong_Returns400()
    {
        var warehouseId = await CreateWarehouseAsync();
        var Location = ValidLocation(warehouseId) with { Code = new string('0', 51) };
        var post = await _client.PostAsJsonAsync("/api/locations", Location);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("code", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var get = await _client.GetAsync($"/api/locations/999999999");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Get_InvalidId_Returns404()
    {
        var get = await _client.GetAsync($"/api/locations/abc");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingLocation_Returns200WithUpdatedData()
    {
        var warehouseId = await CreateWarehouseAsync();
        var post = await _client.PostAsJsonAsync("/api/locations", ValidLocation(warehouseId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<LocationDto>();
        Assert.NotNull(created);

        var updatedLocation = new UpdateLocationDto
        {
            WarehouseId = warehouseId,
            Code = "LOC-00000222",
            Name = "Location 2",
        };

        var put = await _client.PutAsJsonAsync($"/api/locations/{created!.Id}", updatedLocation);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var updated = await put.Content.ReadFromJsonAsync<LocationDto>();
        Assert.Equal("LOC-00000222", updated!.Code);
        Assert.Equal("Location 2", updated!.Name);
    }

    [Fact]
    public async Task Put_UnknownWarehouse_Returns400()
    {
        var warehouseId = await CreateWarehouseAsync();
        var post = await _client.PostAsJsonAsync("/api/locations", ValidLocation(warehouseId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<LocationDto>();
        Assert.NotNull(created);

        var updatedLocation = new UpdateLocationDto
        {
            WarehouseId = 0,
            Code = "LOC-000001111",
            Name = "Location 1",
        };

        var put = await _client.PutAsJsonAsync($"/api/locations/{created!.Id}", updatedLocation);

        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
        var body = await put.Content.ReadAsStringAsync();
        Assert.Contains("warehouse", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Put_UnknownId_Returns404Not()
    {
        var updatedLocation = new UpdateLocationDto
        {
            WarehouseId = 1,
            Code = "LOC-000001111",
            Name = "Location 1",
        };

        var put = await _client.PutAsJsonAsync($"/api/locations/{11111111}", updatedLocation);

        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
        var body = await put.Content.ReadAsStringAsync();
        Assert.Contains("Id", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Delete_ExistingLocation_ThenGetReturns404()
    {
        var warehouseId = await CreateWarehouseAsync();
        var post = await _client.PostAsJsonAsync("/api/locations", ValidLocation(warehouseId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<LocationDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/locations/{created!.Id}");
        var get = await _client.GetAsync($"/api/locations/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404()
    {
        var delete = await _client.DeleteAsync($"/api/locations/9999999");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
