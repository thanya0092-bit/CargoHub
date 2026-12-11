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
        var OrderId = await CreateOrderAsync();


        var shipmentPost = await _client.PostAsJsonAsync("/api/shipments", new CreateClientDto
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

    private static CreateShipmentItemDto ValidShipmentItem()
    {
        CreateShipmentItemDto validShipmentItem = new CreateShipmentItemDto
        {
           
        };

        return validShipmentItem;
    }

}
