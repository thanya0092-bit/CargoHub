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

    [Fact]
    public async Task Post_ValidItem_Returns201AndCanBeRetrieved()
    {
        var itemLineId = await CreateItemLineAsync();
        var itemGroupId = await CreateItemGroupAsync();
        var itemTypeId = await CreateItemTypeAsync();
        var supplierId = await CreateSupplierAsync();
        var item = ValidItem(itemLineId, itemGroupId, itemTypeId, supplierId);
        
        var post = await _client.PostAsJsonAsync("/api/items", item);

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<ItemDto>();

        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/items/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var retrieved = await get.Content.ReadFromJsonAsync<ItemDto>();

        Assert.NotNull(retrieved);
        Assert.Equal("ITEM001", retrieved.Code);
        Assert.Equal("Test item", retrieved.Description);
    }
}
