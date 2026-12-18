using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;
using CargoHub.Api.Data;
using CargoHub.Api.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Integration tests for Inventories. Each request goes through the
/// controller, service, repository and database.
/// </summary>
public class InventoriesEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;
    private readonly CargoHubApiFactory _factory;

    public InventoriesEndpointTests(CargoHubApiFactory factory)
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

    private async Task<int> CreateItemLineAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;

        var itemLine = new ItemLine
        {
            Name = "Test line 1",
            Description = "Test line 1",
            CreatedAt = now,
            UpdatedAt = now
        };

        db.ItemLines.Add(itemLine);
        await db.SaveChangesAsync();
        return itemLine.Id;
    }

    private async Task<int> CreateItemGroupAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;

        var itemGroup = new ItemGroup
        {
            Name = "Test group 1",
            Description = "Test group 1",
            CreatedAt = now,
            UpdatedAt = now
        };

        db.ItemGroups.Add(itemGroup);
        await db.SaveChangesAsync();
        return itemGroup.Id;
    }

    private async Task<int> CreateItemTypeAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;

        var itemType = new ItemType
        {
            Name = "Test type 1",
            Description = "Test type 1",
            CreatedAt = now,
            UpdatedAt = now
        };

        db.ItemTypes.Add(itemType);
        await db.SaveChangesAsync();
        return itemType.Id;
    }

    private async Task<int> CreateSupplierAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = DateTime.UtcNow;

        var supplier = new Supplier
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

        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync();
        return supplier.Id;
    }

    private async Task<int> CreateItemAsync(int itemLineId, int itemGroupId, int itemTypeId, int supplierId)
    {
        var itemTypePost = await _client.PostAsJsonAsync("/api/itemTypes", new CreateItemTypeDto
        {
            Name = "Single",
            Description = "Packaging tier: Single",
        });
        Assert.Equal(HttpStatusCode.Created, itemTypePost.StatusCode);
        var itemType = await itemTypePost.Content.ReadFromJsonAsync<ItemTypeDto>();

        var itemPost = await _client.PostAsJsonAsync("/api/items", new CreateItemDto
        {
            Code = "ITM-000001",
            Description = "Jumbo Summer Sprinkles IJsjes 6 Stuks",
            Barcode = "4313291212776",
            ModelNumber = "VS-10414",
            CommodityCode = 6268604,
            UnitWeight = 5,
            ItemLineId = itemLineId,
            ItemGroupId = itemGroupId,
            ItemTypeId = itemTypeId,
            MinPurchaseQty = 24,
            CaseSize = 6,
            PackagingType = "Case",
            OrderMultiple = 1,
            SupplierId = supplierId,
            SupplierSku = "SKU-9642297",
        });

        Assert.Equal(HttpStatusCode.Created, itemPost.StatusCode);
        var item = await itemPost.Content.ReadFromJsonAsync<ItemDto>();
        return item!.Id;
    }

    private static CreateInventoryDto ValidInventory(int itemId, int locationId)
    {
        CreateInventoryDto validInventory = new CreateInventoryDto
        {
            ItemId = itemId,
            LocationId = locationId,
            QuantityOnHand = 1000,
            QuantityExpected = 100,
            QuantityOrdered = 500,
            QuantityAllocated = 100,
        };
        return validInventory;
    }

    [Fact]
    public async Task Post_ValidInventory_Returns201AndCanBeRetrieved()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();
        var itemId = await CreateItemAsync(itemLineId, itemGroupId, itemTypeId, supplierId);
        var locationId = await CreateLocationAsync();
        var post = await _client.PostAsJsonAsync("/api/inventories", ValidInventory(itemId, locationId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<InventoryDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/inventories/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var fetched = await get.Content.ReadFromJsonAsync<InventoryDto>();
        Assert.Equal(1000, fetched!.QuantityOnHand);
        Assert.Equal(100, fetched.QuantityExpected);
        Assert.Equal(500, fetched!.QuantityOrdered);
        Assert.Equal(100, fetched.QuantityAllocated);
    }

    [Fact]
    public async Task Post_UnknownItem_Returns400()
    {
        var locationId = await CreateLocationAsync();
        var inventory = ValidInventory(999, locationId);

        var post = await _client.PostAsJsonAsync("/api/inventories", inventory);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("item", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_UnknownLocation_Returns400()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();
        var itemId = await CreateItemAsync(itemLineId, itemGroupId, itemTypeId, supplierId);
        var inventory = ValidInventory(itemId, 999);

        var post = await _client.PostAsJsonAsync("/api/inventories", inventory);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("location", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_ExistItemAndLocation_Returns409()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();
        var itemId = await CreateItemAsync(itemLineId, itemGroupId, itemTypeId, supplierId);
        var locationId = await CreateLocationAsync();
        var inventory = ValidInventory(itemId, locationId);
        var first = await _client.PostAsJsonAsync("/api/inventories", inventory);
        var firstBody = await first.Content.ReadAsStringAsync();
        Assert.True(first.StatusCode == HttpStatusCode.Created, firstBody);

        var second = await _client.PostAsJsonAsync("/api/inventories", inventory);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        var body = await second.Content.ReadAsStringAsync();
        Assert.Contains("already exists", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_NegativeQuantity_Returns400()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();
        var itemId = await CreateItemAsync(itemLineId, itemGroupId, itemTypeId, supplierId);
        var locationId = await CreateLocationAsync();
        var inventory = ValidInventory(itemId, locationId) with { QuantityOnHand = -100 };
        var post = await _client.PostAsJsonAsync("/api/inventories", inventory);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("QuantityOnHand", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_AllocatedMoreThanOnHand_Returns400()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();
        var itemId = await CreateItemAsync(itemLineId, itemGroupId, itemTypeId, supplierId);
        var locationId = await CreateLocationAsync();
        var inventory = ValidInventory(itemId, locationId) with { QuantityOnHand = 10, QuantityAllocated = 100 };
        var post = await _client.PostAsJsonAsync("/api/inventories", inventory);
        Assert.Equal(HttpStatusCode.Conflict, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("Allocated", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var get = await _client.GetAsync($"/api/inventories/999999999");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task GetByItem_ReturnsOnlyRowsOfThatItem()
    {
        var locationId = await CreateLocationAsync();
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();
        var itemA = await CreateItemAsync(itemLineId, itemGroupId, itemTypeId, supplierId);
        var itemB = await CreateItemAsync(itemLineId, itemGroupId, itemTypeId, supplierId);

        var postA = await _client.PostAsJsonAsync("/api/inventories", ValidInventory(itemA, locationId));
        Assert.True(postA.StatusCode == HttpStatusCode.Created, await postA.Content.ReadAsStringAsync());

        var postB = await _client.PostAsJsonAsync("/api/inventories", ValidInventory(itemB, locationId));
        Assert.True(postB.StatusCode == HttpStatusCode.Created, await postB.Content.ReadAsStringAsync());

        var get = await _client.GetAsync($"/api/items/{itemA}/inventories");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var rows = await get.Content.ReadFromJsonAsync<List<InventoryDto>>();
        Assert.Single(rows!);
        Assert.All(rows!, r => Assert.Equal(itemA, r.ItemId));
    }

    [Fact]
    public async Task GetByItem_UnknownItem_Returns404()
    {
        var get = await _client.GetAsync($"/api/items/{999}/inventories");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        var body = await get.Content.ReadAsStringAsync();
        Assert.Contains("Item", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetTotalsAvailable_AddsUpAllLocations()
    {
        var locationA = await CreateLocationAsync();
        var locationB = await CreateLocationAsync();
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();
        var item = await CreateItemAsync(itemLineId, itemGroupId, itemTypeId, supplierId);

        var postA = await _client.PostAsJsonAsync("/api/inventories", ValidInventory(item, locationA));
        Assert.True(postA.StatusCode == HttpStatusCode.Created, await postA.Content.ReadAsStringAsync());

        var postB = await _client.PostAsJsonAsync("/api/inventories", ValidInventory(item, locationB));
        Assert.True(postB.StatusCode == HttpStatusCode.Created, await postB.Content.ReadAsStringAsync());

        var get = await _client.GetAsync($"/api/items/{item}/inventories/totals");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var totals = await get.Content.ReadFromJsonAsync<InventoryTotalsDto>();
        Assert.Equal(1800, totals!.TotalAvailable);
    }

    [Fact]
    public async Task Put_ValidData_Returns200WithNewQuantities()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();
        var itemId = await CreateItemAsync(itemLineId, itemGroupId, itemTypeId, supplierId);
        var locationId = await CreateLocationAsync();
        var post = await _client.PostAsJsonAsync("/api/inventories", ValidInventory(itemId, locationId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<InventoryDto>();
        Assert.NotNull(created);

        var updatedInventory = new UpdateInventoryDto
        {
            ItemId = itemId,
            LocationId = locationId,
            QuantityOnHand = 600,
            QuantityExpected = 100,
            QuantityOrdered = 500,
            QuantityAllocated = 100,
        };

        var put = await _client.PutAsJsonAsync($"/api/inventories/{created!.Id}", updatedInventory);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var updated = await put.Content.ReadFromJsonAsync<InventoryDto>();
        Assert.Equal(600, updated!.QuantityOnHand);
    }

    [Fact]
    public async Task Delete_ExistingInventory_ThenGetReturns404()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();
        var itemId = await CreateItemAsync(itemLineId, itemGroupId, itemTypeId, supplierId);
        var locationId = await CreateLocationAsync();
        var post = await _client.PostAsJsonAsync("/api/inventories", ValidInventory(itemId, locationId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<InventoryDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/inventories/{created!.Id}");
        var get = await _client.GetAsync($"/api/inventories/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }
}