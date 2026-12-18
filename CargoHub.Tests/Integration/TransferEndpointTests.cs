using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;
using CargoHub.Api.Data;
using CargoHub.Api.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Integration tests for Transfer. Each request goes through the
/// controller, service, repository and database.
/// </summary>
public class TransferEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;
    private readonly CargoHubApiFactory _factory;

    public TransferEndpointTests(CargoHubApiFactory factory)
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
            Code = $"WH-{Guid.NewGuid():N}"[..8],
            Name = "Warehouse 1",
            City = "Rotterdam",
            ZipCode = "0000AA",
            Province = "Province",
            Country = "NL",
            ContactPhone = "11111111",
            ContactEmail = "email@test.com",
            CreatedAt = now,
            UpdatedAt = now
        };
        db.Warehouses.Add(warehouse);
        await db.SaveChangesAsync();
        return warehouse.Id;
    }

    private async Task<int> CreateLocationAsync()
    {
        var warehouseId = await CreateWarehouseAsync();

        var locationPost = await _client.PostAsJsonAsync("/api/locations", new CreateLocationDto
        {
            WarehouseId = warehouseId,
            Code = $"LOC-{Guid.NewGuid():N}"[..12],
            Name = "Location 1",
        });

        var locationBody = await locationPost.Content.ReadAsStringAsync();
        Assert.True(locationPost.StatusCode == HttpStatusCode.Created, locationBody);
        var location = await locationPost.Content.ReadFromJsonAsync<LocationDto>();
        return location!.Id;
    }

    private async Task<CreateTransferDto> ValidTransferAsync()
    {
        var fromLocationId = await CreateLocationAsync();
        var toLocationId = await CreateLocationAsync();

        return new CreateTransferDto
        {
            Reference = $"TR-{Guid.NewGuid():N}"[..10],
            FromLocationId = fromLocationId,
            ToLocationId = toLocationId,
            TransferStatus = "Scheduled"
        };
    }

    [Fact]
    public async Task Post_EmptyReference_Returns400()
    {
        var transfer = await ValidTransferAsync();
        transfer = transfer with { Reference = "" };

        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }

    [Fact]
    public async Task Post_SameFromAndToLocation_Returns400()
    {
        var locationId = await CreateLocationAsync();
        var transfer = new CreateTransferDto
        {
            Reference = "TR-SAME",
            FromLocationId = locationId,
            ToLocationId = locationId,
            TransferStatus = "Scheduled"
        };

        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("must be different", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_UnknownFromLocation_Returns400()
    {
        var toLocationId = await CreateLocationAsync();
        var transfer = new CreateTransferDto
        {
            Reference = "TR-UNKNOWN-FROM",
            FromLocationId = 999999999,
            ToLocationId = toLocationId,
            TransferStatus = "Scheduled"
        };

        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("location", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_UnknownToLocation_Returns400()
    {
        var fromLocationId = await CreateLocationAsync();
        var transfer = new CreateTransferDto
        {
            Reference = "TR-UNKNOWN-TO",
            FromLocationId = fromLocationId,
            ToLocationId = 999999999,
            TransferStatus = "Scheduled"
        };

        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("location", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_InvalidTransferStatus_Returns400()
    {
        var transfer = await ValidTransferAsync();
        transfer = transfer with { TransferStatus = "NotAStatus" };

        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }

    [Fact]
    public async Task Post_ValidTransfer_Returns201AndCanBeRetrieved()
    {
        var transfer = await ValidTransferAsync();
        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<TransferDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/transfers/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var fetched = await get.Content.ReadFromJsonAsync<TransferDto>();
        Assert.Equal(transfer.Reference, fetched!.Reference);
        Assert.Equal(transfer.FromLocationId, fetched.FromLocationId);
        Assert.Equal(transfer.ToLocationId, fetched.ToLocationId);
        Assert.Equal("Scheduled", fetched.TransferStatus);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var get = await _client.GetAsync($"/api/transfers/999999999");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingTransfer_Returns200WithUpdatedData()
    {
        var transfer = await ValidTransferAsync();
        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<TransferDto>();
        Assert.NotNull(created);

        var newFromLocationId = await CreateLocationAsync();
        var newToLocationId = await CreateLocationAsync();
        var updatedTransfer = new UpdateTransferDto
        {
            Reference = "TR-UPDATED",
            FromLocationId = newFromLocationId,
            ToLocationId = newToLocationId,
            TransferStatus = "Processed"
        };

        var put = await _client.PutAsJsonAsync($"/api/transfers/{created!.Id}", updatedTransfer);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var updated = await put.Content.ReadFromJsonAsync<TransferDto>();
        Assert.Equal("TR-UPDATED", updated!.Reference);
        Assert.Equal("Processed", updated.TransferStatus);
    }

    [Fact]
    public async Task Put_SameFromAndToLocation_Returns400()
    {
        var transfer = await ValidTransferAsync();
        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<TransferDto>();
        Assert.NotNull(created);

        var updatedTransfer = new UpdateTransferDto
        {
            Reference = "TR-UPDATED",
            FromLocationId = transfer.FromLocationId,
            ToLocationId = transfer.FromLocationId,
            TransferStatus = "Scheduled"
        };

        var put = await _client.PutAsJsonAsync($"/api/transfers/{created!.Id}", updatedTransfer);

        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
    }

    [Fact]
    public async Task Put_UnknownFromLocation_Returns400()
    {
        var transfer = await ValidTransferAsync();
        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<TransferDto>();
        Assert.NotNull(created);

        var updatedTransfer = new UpdateTransferDto
        {
            Reference = "TR-UPDATED",
            FromLocationId = 999999999,
            ToLocationId = transfer.ToLocationId,
            TransferStatus = "Scheduled"
        };

        var put = await _client.PutAsJsonAsync($"/api/transfers/{created!.Id}", updatedTransfer);

        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
    }

    [Fact]
    public async Task Put_UnknownToLocation_Returns400()
    {
        var transfer = await ValidTransferAsync();
        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<TransferDto>();
        Assert.NotNull(created);

        var updatedTransfer = new UpdateTransferDto
        {
            Reference = "TR-UPDATED",
            FromLocationId = transfer.FromLocationId,
            ToLocationId = 999999999,
            TransferStatus = "Scheduled"
        };

        var put = await _client.PutAsJsonAsync($"/api/transfers/{created!.Id}", updatedTransfer);

        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
    }

    [Fact]
    public async Task Put_UnknownId_Returns404()
    {
        var newFromLocationId = await CreateLocationAsync();
        var newToLocationId = await CreateLocationAsync();
        var updatedTransfer = new UpdateTransferDto
        {
            Reference = "TR-UPDATED",
            FromLocationId = newFromLocationId,
            ToLocationId = newToLocationId,
            TransferStatus = "Scheduled"
        };

        var put = await _client.PutAsJsonAsync($"/api/transfers/999999999", updatedTransfer);

        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingTransfer_Returns204_then404()
    {
        var transfer = await ValidTransferAsync();
        var post = await _client.PostAsJsonAsync("/api/transfers", transfer);

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<TransferDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/transfers/{created!.Id}");
        var get = await _client.GetAsync($"/api/transfers/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404()
    {
        var delete = await _client.DeleteAsync($"/api/transfers/999999999");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}