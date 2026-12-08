using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;


public class OrderEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;

    public OrderEndpointTests(CargoHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }
    private static CreateWarehouseDto ValidWarehouse()
    {
        CreateWarehouseDto newWarehouse = new CreateWarehouseDto
        {
            Code = "VGH-AMB",
            Name = "Jumbo Rotterdam",
            Address = "Rotterdamstraat 12",
            City = "Rotterdam",
            ZipCode = "1111KK",
            Province = "Limburg",
            Country = "Belgium",
            ContactName = "Marjolein",
            ContactPhone = "1111111111",
            ContactEmail = "Marjolein@gmail.com"
        };
        return newWarehouse;
    }

    private async Task<int> CreateClientAsync()
    {
        CreateClientDto newClient = new CreateClientDto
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
        };
        var post = await _client.PostAsJsonAsync("/api/clients", newClient);
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<ClientDto>();
        return created!.Id;
    }

    private async Task<int> CreateWarehouseAsync()
    {

        var post = await _client.PostAsJsonAsync("/api/warehouses", ValidWarehouse());
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<WarehouseDto>();

        return created!.Id;
    }

    private static CreateOrdersDto ValidOrder(int clientId, int warehouseId)
    {
        CreateOrdersDto newOrder = new CreateOrdersDto
        {
            ClientId = clientId,
            RequestDate = new DateTime(2027, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            CustomerPoNumber = "PO-12345",
            ShippingNotes = "Poison",
            WarehouseId = warehouseId
        };

        return newOrder;
    }


    [Fact]
    public async Task Post_ValidOrder_Returns201AndCanBeRetrieved()
    {
        var clientId = await CreateClientAsync();
        var warehouseId = await CreateWarehouseAsync();


        // act
        var post = await _client.PostAsJsonAsync("/api/orders", ValidOrder(clientId, warehouseId));
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<OrdersDto>();

        // act: retrieve the order
        var get = await _client.GetAsync($"/api/orders/{created!.Id}"); // status code + body

        // assert
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var retrieved = await get.Content.ReadFromJsonAsync<OrdersDto>();
        Assert.Equal("PO-12345", retrieved!.CustomerPoNumber);
        Assert.Equal(clientId, retrieved.ClientId);
        Assert.Equal(warehouseId, retrieved.WarehouseId);
        Assert.Equal("Pending", retrieved.OrderStatus);

    }

    [Fact]
    public async Task Post_UnknownClient_Returns400()
    {
        // arrange
        var warehouseId = await CreateWarehouseAsync();
        var order = ValidOrder(99999, warehouseId);


        // act
        var response = await _client.PostAsJsonAsync("/api/orders", order);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }


    [Fact]
    public async Task Post_UnknownWarehouse_Returns400()
    {
        // arrange
        var clientId = await CreateClientAsync();
        var order = ValidOrder(clientId, 99999);


        // act
        var response = await _client.PostAsJsonAsync("/api/orders", order);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    [Fact]
    public async Task Post_EmptyCustomerPoNumber_Returns400()
    {
        // arrange
        var clientId = await CreateClientAsync();
        var warehouseId = await CreateWarehouseAsync();
        var order = ValidOrder(clientId, warehouseId) with { CustomerPoNumber = "" };

        // act
        var response = await _client.PostAsJsonAsync("/api/orders", order);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        // act
        var response = await _client.GetAsync("/api/orders/99999");

        // assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingOrder_Returns200WithUpdatedData()
    {
        // arrange
        var clientId = await CreateClientAsync();
        var warehouseId = await CreateWarehouseAsync();
        var post = await _client.PostAsJsonAsync("/api/orders", ValidOrder(clientId, warehouseId));
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<OrdersDto>();


        var updatedOrder = new UpdateOrdersDto
        {
            ClientId = clientId,
            RequestDate = new DateTime(2027, 2, 20, 0, 0, 0, DateTimeKind.Utc),
            CustomerPoNumber = "PO-99999",
            OrderStatus = "Shipped",
            ShippingNotes = "Fragile",
            WarehouseId = warehouseId
        };

        // act
        var put = await _client.PutAsJsonAsync($"/api/orders/{created!.Id}", updatedOrder);

        // assert
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var updated = await put.Content.ReadFromJsonAsync<OrdersDto>();
        Assert.Equal("PO-99999", updated!.CustomerPoNumber);
        Assert.Equal("Shipped", updated.OrderStatus);
        Assert.Equal("Fragile", updated.ShippingNotes);
        Assert.Equal(new DateTime(2027, 2, 20, 0, 0, 0, DateTimeKind.Utc), updated.RequestDate);
    }

    [Fact]
    public async Task Put_UnknownId_Returns404()
    {
        // arrange
        var clientId = await CreateClientAsync();
        var warehouseId = await CreateWarehouseAsync();

        var updatedOrder = new UpdateOrdersDto
        {
            ClientId = clientId,
            RequestDate = new DateTime(2027, 2, 20, 0, 0, 0, DateTimeKind.Utc),
            CustomerPoNumber = "PO-99999",
            OrderStatus = "Shipped",
            WarehouseId = warehouseId
        };


        // act
        var response = await _client.PutAsJsonAsync("/api/orders/9999999", updatedOrder);

        // assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    [Fact]
    public async Task Delete_ExistingOrder_Returns204_then404()
    {
        // arrange
        var clientId = await CreateClientAsync();
        var warehouseId = await CreateWarehouseAsync();
        var post = await _client.PostAsJsonAsync("/api/orders", ValidOrder(clientId, warehouseId));
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<OrdersDto>();

        // act
        var delete = await _client.DeleteAsync($"/api/orders/{created!.Id}");
        var get = await _client.GetAsync($"/api/orders/{created.Id}");

        // assert
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404()
    {
        // act
        var delete = await _client.DeleteAsync("/api/orders/99999");

        // assert
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
