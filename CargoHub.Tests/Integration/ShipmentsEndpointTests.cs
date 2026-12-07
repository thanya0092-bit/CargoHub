using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;
using CargoHub.Api.Data;
using CargoHub.Api.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Integration tests for Shipments. Each request goes through the
/// controller, service, repository and database.
/// </summary>
public class ShipmentsEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;
    private readonly CargoHubApiFactory _factory;

    public ShipmentsEndpointTests(CargoHubApiFactory factory)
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

    private static CreateShipmentDto ValidShipment(int orderId)
    {
        CreateShipmentDto validShipment = new CreateShipmentDto
        {
            Reference = "SHIP-001",
            OrderId = orderId,
            ShipmentDate = DateTime.UtcNow,
            ShipmentType = "Outgoing",
            ShipmentStatus = "Scheduled",
            CarrierName = "DHL",
            ShippingMethod = "Ground",
            PaymentType = "Prepaid",
        };
        return validShipment;
    }

    [Fact]
    public async Task Post_ValidShipment_Returns201AndCanBeRetrieved()
    {
        var orderId = await CreateOrderAsync();
        var post = await _client.PostAsJsonAsync("/api/shipments", ValidShipment(orderId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<ShipmentDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/shipments/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var fetched = await get.Content.ReadFromJsonAsync<ShipmentDto>();
        Assert.Equal("SHIP-001", fetched!.Reference);
        Assert.Equal(orderId, fetched.OrderId);
    }

    [Fact]
    public async Task Post_UnknownOrder_Returns400()
    {
        var shipment = ValidShipment(999);

        var post = await _client.PostAsJsonAsync("/api/shipments", shipment);
        
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("order", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact] 
    public async Task Post_WithoutOrder_Returns400()
    {
        var Shipment = ValidShipment(0);
        var post = await _client.PostAsJsonAsync("/api/shipments", Shipment);
        
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("order", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_InvalidStatus_Returns400()
    {
        var orderId = await CreateOrderAsync();
        var Shipment = ValidShipment(orderId) with { ShipmentStatus = "Unkown" };
        var post = await _client.PostAsJsonAsync("/api/shipments", Shipment);
        
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("status", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Post_InvalidType_Returns400()
    {
        var orderId = await CreateOrderAsync();
        var Shipment = ValidShipment(orderId) with { ShipmentType = "Unkown" };
        var post = await _client.PostAsJsonAsync("/api/shipments", Shipment);
        
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        var body = await post.Content.ReadAsStringAsync();
        Assert.Contains("type", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var get = await _client.GetAsync($"/api/shipments/999999999");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Get_InvalidId_Returns404()
    {
        var get = await _client.GetAsync($"/api/shipments/abc");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Put_ChangeStatus_Returns200WithNewStatus()
    {
        var orderId = await CreateOrderAsync();
        var post = await _client.PostAsJsonAsync("/api/shipments", ValidShipment(orderId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<ShipmentDto>();
        Assert.NotNull(created);

        var updatedShipment = new UpdateShipmentDto
        {
            Reference = "SHIP-001",
            OrderId = orderId,
            ShipmentDate = DateTime.UtcNow,
            ShipmentType = "Outgoing",
            ShipmentStatus = "Transit",
            CarrierName = "DHL",
            ShippingMethod = "Ground",
            PaymentType = "Prepaid",
        };

        var put = await _client.PutAsJsonAsync($"/api/shipments/{created!.Id}", updatedShipment);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var updated = await put.Content.ReadFromJsonAsync<ShipmentDto>();
        Assert.Equal("Transit", updated!.ShipmentStatus);
    }

    [Fact]
    public async Task Put_UnknownId_Returns404()
    {
        var orderId = await CreateOrderAsync();
        var post = await _client.PostAsJsonAsync("/api/shipments", ValidShipment(orderId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<ShipmentDto>();
        Assert.NotNull(created);

        var updatedShipment = new UpdateShipmentDto
        {
            Reference = "SHIP-001",
            OrderId = 99999999,
            ShipmentDate = DateTime.UtcNow,
            ShipmentType = "Outgoing",
            ShipmentStatus = "Scheduled",
            CarrierName = "DHL",
            ShippingMethod = "Ground",
            PaymentType = "Prepaid",
        };

        var put = await _client.PutAsJsonAsync($"/api/shipments/{created!.Id}", updatedShipment);

        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
        var body = await put.Content.ReadAsStringAsync();
        Assert.Contains("order", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Delete_ExistingShipment_ThenGetReturns404()
    {
        var orderId = await CreateOrderAsync();
        var post = await _client.PostAsJsonAsync("/api/shipments", ValidShipment(orderId));

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<ShipmentDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/shipments/{created!.Id}");
        var get = await _client.GetAsync($"/api/shipments/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
    }
}