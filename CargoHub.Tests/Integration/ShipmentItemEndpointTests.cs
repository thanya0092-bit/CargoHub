using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;
using CargoHub.Api.Data;
using CargoHub.Api.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Integration tests for ShipmentItems. Each request goes through the
/// controller, service, repository and database.
/// </summary>
public class ShipmentItemsEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;
    private readonly CargoHubApiFactory _factory;

    public ShipmentItemsEndpointTests(CargoHubApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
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

    private async Task<int> CreateOrderAsync()
    {
        var warehouseId = await CreateWarehouseAsync();


        var clientPost = await _client.PostAsJsonAsync("/api/clients", new CreateClientDto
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
        });

        Assert.Equal(HttpStatusCode.Created, clientPost.StatusCode);
        var client = await clientPost.Content.ReadFromJsonAsync<ClientDto>();

        var orderPost = await _client.PostAsJsonAsync("/api/orders", new CreateOrdersDto
        {
            ClientId = client!.Id,
            RequestDate = new DateTime(2025, 2, 22, 11, 31, 51, DateTimeKind.Utc),
            CustomerPoNumber = "PO-984166",
            ShippingNotes = null,
            WarehouseId = warehouseId,
            ShipToClientId = client.Id,
            BillToClientId = client.Id,
        });
        var orderBody = await orderPost.Content.ReadAsStringAsync();
        Assert.True(orderPost.StatusCode == HttpStatusCode.Created, orderBody);
        var order = await orderPost.Content.ReadFromJsonAsync<OrdersDto>();
        return order!.Id;
    }

    private async Task<int> CreateShipmentAsync()
    {
        var orderId = await CreateOrderAsync();

        var shipmentPost = await _client.PostAsJsonAsync("/api/shipments", new CreateShipmentDto
        {
            Reference = "SHIP-001",
            OrderId = orderId,
            ShipmentDate = DateTime.UtcNow,
            ShipmentType = "Outgoing",
            ShipmentStatus = "Scheduled",
            CarrierName = "DHL",
            ShippingMethod = "Ground",
            PaymentType = "Prepaid",
        });

        Assert.True(shipmentPost.StatusCode == HttpStatusCode.Created, await shipmentPost.Content.ReadAsStringAsync());
        var shipment = await shipmentPost.Content.ReadFromJsonAsync<ShipmentDto>();
        return shipment!.Id;
    }

    private async Task<int> CreateItemAsync()
    {
        var itemLinePost = await _client.PostAsJsonAsync("/api/itemLines", new CreateItemLineDto
        {
            Name = "Bier en wijn",
            Description = "Jumbo assortment line: Brood en gebak"
        });
        var itemLine = await itemLinePost.Content.ReadFromJsonAsync<ItemLineDto>();

        var itemGroupPost = await _client.PostAsJsonAsync("/api/itemGroups", new CreateItemGroupDto
        {
            Name = "Vers",
            Description = "Temperature/handling regime: Vers"
        });
        var itemGroup = await itemGroupPost.Content.ReadFromJsonAsync<ItemGroupDto>();

        var itemTypePost = await _client.PostAsJsonAsync("/api/itemTypes", new CreateItemTypeDto
        {
            Name = "Vers",
            Description = "Temperature/handling regime: Vers"
        });
        var itemType = await itemTypePost.Content.ReadFromJsonAsync<ItemTypeDto>();

        var SupplierId = await CreateSupplierAsync();

        var itemPost = await _client.PostAsJsonAsync("/api/items", new CreateItemDto
        {
            Code = $"ITM-{Guid.NewGuid():N}"[..12],
            Description = "Jumbo Summer Sprinkles IJsjes 6 Stuks",
            Barcode = "4313291212776",
            ModelNumber = "VS-10414",
            CommodityCode = 6268604,
            UnitWeight = 5,
            ItemLineId = itemLine!.Id,
            ItemGroupId = itemGroup!.Id,
            ItemTypeId = itemType!.Id,
            MinPurchaseQty = 24,
            CaseSize = 6,
            PackagingType = "Case",
            OrderMultiple = 1,
            SupplierId = SupplierId,
            SupplierSku = "SKU-9642297",
        });
        Assert.Equal(HttpStatusCode.Created, itemPost.StatusCode);
        var item = await itemPost.Content.ReadFromJsonAsync<ItemDto>();
        return item!.Id;
    }

    private static CreateShipmentItemDto ValidShipmentItem(int shipmentId, int itemId)
    {

        CreateShipmentItemDto validShipmentItem = new CreateShipmentItemDto
        {
            ShipmentId = shipmentId,
            ItemId = itemId,
            Amount = 20,
        };
        return validShipmentItem;
    }

    [Fact]
    public async Task GetItems_ShipmentWithItems_ReturnsOnlyItsItems()
    {
        var itemA = await CreateItemAsync();
        var itemB = await CreateItemAsync();
        var shipmentA = await CreateShipmentAsync();
        var shipmentB = await CreateShipmentAsync();

        // item on A
        var postA = await _client.PostAsJsonAsync("/api/shipmentItems", ValidShipmentItem(shipmentA, itemA));
        Assert.True(postA.StatusCode == HttpStatusCode.Created, await postA.Content.ReadAsStringAsync());

        // item on B
        var postB = await _client.PostAsJsonAsync("/api/shipmentItems", ValidShipmentItem(shipmentB, itemB));
        Assert.True(postB.StatusCode == HttpStatusCode.Created, await postB.Content.ReadAsStringAsync());

        var get = await _client.GetAsync($"/api/shipments/{shipmentA}/items");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var items = await get.Content.ReadFromJsonAsync<List<ShipmentItemDto>>();
        Assert.Single(items!);
        Assert.Equal(itemA, items![0].ItemId);
        Assert.Equal(shipmentA, items[0].ShipmentId);
    }

    [Fact]
    public async Task GetItems_ShipmentWithoutItems_ReturnsEmptyList()
    {
        var shipmentId = await CreateShipmentAsync();

        var get = await _client.GetAsync($"/api/shipments/{shipmentId}/items");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var items = await get.Content.ReadFromJsonAsync<List<ShipmentItemDto>>();
        Assert.Empty(items!);
    }

    [Fact]
    public async Task GetItems_UnknownShipment_Returns404()
    {

        var get = await _client.GetAsync($"/api/shipments/999999/items");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task AddItem_Valid_Returns201()
    {
        var shipmentId = await CreateShipmentAsync();
        var itemId = await CreateItemAsync();
        var post = await _client.PostAsJsonAsync("/api/shipmentItems", ValidShipmentItem(shipmentId, itemId));
        Assert.True(post.StatusCode == HttpStatusCode.Created, await post.Content.ReadAsStringAsync());
        var created = await post.Content.ReadFromJsonAsync<ShipmentItemDto>();
        Assert.Equal(shipmentId, created!.ShipmentId);
        Assert.Equal(itemId, created.ItemId);

        var get = await _client.GetAsync($"/api/shipments/{shipmentId}/items");
        var items = await get.Content.ReadFromJsonAsync<List<ShipmentItemDto>>();
        Assert.Contains(items!, i => i.ItemId == itemId);
    }

    [Fact]
    public async Task AddItem_UnknownItem_Returns400()
    {
        var shipmentId = await CreateShipmentAsync();
        var itemId = 999999;
        var post = await _client.PostAsJsonAsync("/api/shipmentItems", ValidShipmentItem(shipmentId, itemId));
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("no item with id", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AddItem_AmountZero_Returns400()
    {
        var shipmentId = await CreateShipmentAsync();
        var itemId = await CreateItemAsync();
        var shipmentItem = ValidShipmentItem(shipmentId, itemId) with { Amount = 0 };
        var post = await _client.PostAsJsonAsync("/api/shipmentItems", shipmentItem);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("amount", body, StringComparison.OrdinalIgnoreCase);
        var get = await _client.GetAsync($"/api/shipments/{shipmentId}/items");
        var items = await get.Content.ReadFromJsonAsync<List<ShipmentItemDto>>();
        Assert.Empty(items!);
    }

    [Fact]
    public async Task AddItem_UnknownShipment_Returns400()
    {
        var shipmentId = 999999;
        var itemId = await CreateItemAsync();
        var post = await _client.PostAsJsonAsync("/api/shipmentItems", ValidShipmentItem(shipmentId, itemId));
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("no shipment with id", body, StringComparison.OrdinalIgnoreCase);
    }
}
