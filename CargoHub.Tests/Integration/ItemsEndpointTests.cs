using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;
using CargoHub.Api.Data;
using CargoHub.Api.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CargoHub.Tests.Integration;

public class ItemEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;
    private readonly CargoHubApiFactory _factory;

    public ItemEndpointTests(CargoHubApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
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

    private static CreateItemDto ValidItem(int itemLineId, int itemGroupId, int itemTypeId, int supplierId)
    {
        return new CreateItemDto
        {
            Code = "ITEM001",
            Description = "Test item",
            Barcode = "123456789",
            ModelNumber = "MODEL001",
            CommodityCode = 1234,
            UnitWeight = 2.5m,
            MinPurchaseQty = 1,
            CaseSize = 10,
            PackagingType = "Carton",
            OrderMultiple = 5,
            SupplierSku = "SUP001",
            ItemLineId = itemLineId,
            ItemGroupId = itemGroupId,
            ItemTypeId = itemTypeId,
            SupplierId = supplierId
        };
    }

    // Helper function to avoid copy pasting a lot
    private async Task<ItemDto> CreateItemAsync()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();

        var item = ValidItem(
            itemLineId,
            itemGroupId,
            itemTypeId,
            supplierId);

        var response = await _client.PostAsJsonAsync("/api/items", item);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<ItemDto>();

        Assert.NotNull(created);

        return created;
    }

    [Fact]
    public async Task Post_ValidItem_Returns201AndCanBeRetrieved()
    {
        var created = CreateItemAsync();

        var get = await _client.GetAsync($"/api/items/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var retrieved = await get.Content.ReadFromJsonAsync<ItemDto>();

        Assert.NotNull(retrieved);
        Assert.Equal("ITEM001", retrieved.Code);
        Assert.Equal("Test item", retrieved.Description);
    }

    [Fact]
    public async Task GetAll_Returns200AndContainsCreatedItem()
    {
        var created = await CreateItemAsync();

        var response = await _client.GetAsync("/api/items");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var items = await response.Content.ReadFromJsonAsync<List<ItemDto>>();

        Assert.NotNull(items);
        Assert.Contains(items, item => item.Id == created.Id);
    }

    [Fact]
    public async Task Get_ExistingId_Returns200WithCorrectItem()
    {
        var created = await CreateItemAsync();

        var response = await _client.GetAsync($"/api/items/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var retrieved = await response.Content.ReadFromJsonAsync<ItemDto>();

        Assert.NotNull(retrieved);
        Assert.Equal(created.Id, retrieved.Id);
        Assert.Equal("ITEM001", retrieved.Code);
        Assert.Equal("Test item", retrieved.Description);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var response = await _client.GetAsync("/api/items/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_InvalidItem_Returns400()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();

        var item = ValidItem(
            itemLineId,
            itemGroupId,
            itemTypeId,
            supplierId) with
        {
            Code = ""
        };

        var response = await _client.PostAsJsonAsync("/api/items", item);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingItem_Returns200WithUpdatedData()
    {
        var created = await CreateItemAsync();

        var updatedItem = new UpdateItemDto
        {
            Code = "ITEM002",
            Description = "Updated test item",
            Barcode = "987654321",
            ModelNumber = "MODEL002",
            CommodityCode = 5678,
            UnitWeight = 3.5m,
            MinPurchaseQty = 2,
            CaseSize = 20,
            PackagingType = "Case",
            OrderMultiple = 10,
            SupplierSku = "SUP002",
            ItemLineId = created.ItemLineId,
            ItemGroupId = created.ItemGroupId,
            ItemTypeId = created.ItemTypeId,
            SupplierId = created.SupplierId
        };

        var response = await _client.PutAsJsonAsync(
            $"/api/items/{created.Id}",
            updatedItem);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await response.Content.ReadFromJsonAsync<ItemDto>();

        Assert.NotNull(updated);
        Assert.Equal(created.Id, updated.Id);
        Assert.Equal("ITEM002", updated.Code);
        Assert.Equal("Updated test item", updated.Description);
        Assert.Equal("987654321", updated.Barcode);
        Assert.Equal(3.5m, updated.UnitWeight);
    }

    [Fact]
    public async Task Put_UnknownId_Returns404()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();

        var updatedItem = new UpdateItemDto
        {
            Code = "ITEM002",
            Description = "Updated test item",
            Barcode = "987654321",
            ModelNumber = "MODEL002",
            CommodityCode = 5678,
            UnitWeight = 3.5m,
            MinPurchaseQty = 2,
            CaseSize = 20,
            PackagingType = "Case",
            OrderMultiple = 10,
            SupplierSku = "SUP002",
            ItemLineId = itemLineId,
            ItemGroupId = itemGroupId,
            ItemTypeId = itemTypeId,
            SupplierId = supplierId
        };

        var response = await _client.PutAsJsonAsync("/api/items/999999", updatedItem);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingItem_Returns204AndThen404()
    {
        var created = await CreateItemAsync();

        var delete = await _client.DeleteAsync($"/api/items/{created.Id}");

        var get = await _client.GetAsync($"/api/items/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404()
    {
        var response = await _client.DeleteAsync("/api/items/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

}
