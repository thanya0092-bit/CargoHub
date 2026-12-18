using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;
using CargoHub.Api.Data;
using CargoHub.Api.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Integration tests for TransferItem. Each request goes through the
/// controller, service, repository and database.
/// </summary>
public class TransferItemEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;
    private readonly CargoHubApiFactory _factory;

    public TransferItemEndpointTests(CargoHubApiFactory factory)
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

    private async Task<int> CreateTransferAsync()
    {
        var fromLocationId = await CreateLocationAsync();
        var toLocationId = await CreateLocationAsync();

        var transferPost = await _client.PostAsJsonAsync("/api/transfers", new CreateTransferDto
        {
            Reference = $"TR-{Guid.NewGuid():N}"[..10],
            FromLocationId = fromLocationId,
            ToLocationId = toLocationId,
            TransferStatus = "Scheduled"
        });

        var transferBody = await transferPost.Content.ReadAsStringAsync();
        Assert.True(transferPost.StatusCode == HttpStatusCode.Created, transferBody);
        var transfer = await transferPost.Content.ReadFromJsonAsync<TransferDto>();
        return transfer!.Id;
    }

    private async Task<int> CreateItemLineAsync()
    {
        var post = await _client.PostAsJsonAsync("/api/itemlines", new CreateItemLineDto
        {
            Name = "Aardappel",
            Description = "Jumbo assortiment line: Aardappelen"
        });

        var body = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, body);
        var created = await post.Content.ReadFromJsonAsync<ItemLineDto>();
        return created!.Id;
    }

    private async Task<int> CreateItemGroupAsync()
    {
        var post = await _client.PostAsJsonAsync("/api/itemgroups", new CreateItemGroupDto
        {
            Name = "Aardappel",
            Description = "Jumbo assortiment line: Aardappelen"
        });

        var body = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, body);
        var created = await post.Content.ReadFromJsonAsync<ItemGroupDto>();
        return created!.Id;
    }

    private async Task<int> CreateItemTypeAsync()
    {
        var post = await _client.PostAsJsonAsync("/api/itemtypes", new CreateItemTypeDto
        {
            Name = "Aardappel",
            Description = "Jumbo assortiment line: Aardappelen"
        });

        var body = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, body);
        var created = await post.Content.ReadFromJsonAsync<ItemTypeDto>();
        return created!.Id;
    }

    private async Task<int> CreateSupplierAsync()
    {
        var post = await _client.PostAsJsonAsync("/api/suppliers", new CreateSupplierDto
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
        });

        var body = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, body);
        var created = await post.Content.ReadFromJsonAsync<SupplierDto>();
        return created!.Id;
    }

    private async Task<int> CreateItemAsync()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();

        var post = await _client.PostAsJsonAsync("/api/items", new CreateItemDto
        {
            Code = $"ITM-{Guid.NewGuid():N}"[..10],
            Description = "Jumbo sprinkle",
            Barcode = "111111111",
            ModelNumber = "VS-12345",
            CommodityCode = 111111,
            UnitWeight = 1m,
            MinPurchaseQty = 1,
            CaseSize = 5,
            PackagingType = "Case",
            OrderMultiple = 5,
            SupplierSku = "SKU-12345",
            ItemLineId = itemLineId,
            ItemGroupId = itemGroupId,
            ItemTypeId = itemTypeId,
            SupplierId = supplierId
        });

        var body = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, body);
        var item = await post.Content.ReadFromJsonAsync<ItemDto>();
        return item!.Id;
    }

    private static CreateTransferItemDto ValidTransferItem(int transferId, int itemId)
    {
        return new CreateTransferItemDto
        {
            TransferId = transferId,
            ItemId = itemId,
            Amount = 5
        };
    }

    [Fact]
    public async Task Post_ValidTransferItem_Returns201AndCanBeRetrieved()
    {
        var transferId = await CreateTransferAsync();
        var itemId = await CreateItemAsync();

        var post = await _client.PostAsJsonAsync("/api/transferitems", ValidTransferItem(transferId, itemId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<TransferItemDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/transferitems/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var fetched = await get.Content.ReadFromJsonAsync<TransferItemDto>();
        Assert.Equal(transferId, fetched!.TransferId);
        Assert.Equal(itemId, fetched.ItemId);
        Assert.Equal(5, fetched.Amount);
    }

    [Fact]
    public async Task Post_UnknownTransfer_Returns400()
    {
        var itemId = await CreateItemAsync();
        var transferItem = ValidTransferItem(999999999, itemId);

        var post = await _client.PostAsJsonAsync("/api/transferitems", transferItem);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("transfer", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_UnknownItem_Returns400()
    {
        var transferId = await CreateTransferAsync();
        var transferItem = ValidTransferItem(transferId, 999999999);

        var post = await _client.PostAsJsonAsync("/api/transferitems", transferItem);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("item", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_AmountZero_Returns400()
    {
        var transferId = await CreateTransferAsync();
        var itemId = await CreateItemAsync();
        var transferItem = ValidTransferItem(transferId, itemId) with { Amount = 0 };

        var post = await _client.PostAsJsonAsync("/api/transferitems", transferItem);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var get = await _client.GetAsync($"/api/transferitems/999999999");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingTransferItem_Returns204_then404()
    {
        var transferId = await CreateTransferAsync();
        var itemId = await CreateItemAsync();
        var post = await _client.PostAsJsonAsync("/api/transferitems", ValidTransferItem(transferId, itemId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<TransferItemDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/transferitems/{created!.Id}");
        var get = await _client.GetAsync($"/api/transferitems/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404()
    {
        var delete = await _client.DeleteAsync($"/api/transferitems/999999999");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}