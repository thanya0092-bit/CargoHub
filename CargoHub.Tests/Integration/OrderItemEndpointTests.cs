using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

public class OrderItemEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;

    public OrderItemEndpointTests(CargoHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<int> CreateOrderAsync()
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
        var clientPost = await _client.PostAsJsonAsync("/api/clients", newClient);
        Assert.Equal(HttpStatusCode.Created, clientPost.StatusCode);
        var client = await clientPost.Content.ReadFromJsonAsync<ClientDto>();

        var warehouses = await _client.GetFromJsonAsync<List<WarehouseDto>>("/api/warehouses");
        Assert.NotEmpty(warehouses!);

        CreateOrdersDto newOrder = new CreateOrdersDto
        {
            ClientId = client!.Id,
            RequestDate = new DateTime(2027, 1, 15, 0, 0, 0, DateTimeKind.Utc),
            CustomerPoNumber = "PO-12345",
            WarehouseId = warehouses![0].Id
        };
        var orderPost = await _client.PostAsJsonAsync("/api/orders", newOrder);
        Assert.Equal(HttpStatusCode.Created, orderPost.StatusCode);
        var order = await orderPost.Content.ReadFromJsonAsync<OrdersDto>();

        return order!.Id;
    }


    private async Task<int> GetItemIdAsync()
    {
        var get = await _client.GetAsync("/api/items");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var items = await get.Content.ReadFromJsonAsync<List<ItemDto>>();
        Assert.NotEmpty(items!);

        return items![0].Id;
    }

    private static CreateOrderItemDto ValidOrderItem(int orderId, int itemId)
    {
        CreateOrderItemDto newOrderItem = new CreateOrderItemDto
        {
            OrderId = orderId,
            ItemId = itemId,
            Amount = 5,
            UnitPrice = 2.50m
        };

        return newOrderItem;
    }

    [Fact]
    public async Task Post_ValidOrderItem_Returns201AndCanBeRetrieved()
    {
        // arrange
        var orderId = await CreateOrderAsync();
        var itemId = await GetItemIdAsync();

        // act: create the order item
        var post = await _client.PostAsJsonAsync("/api/orderitems", ValidOrderItem(orderId, itemId));
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<OrderItemDto>();

        // act: retrieve the order item
        var get = await _client.GetAsync($"/api/orderitems/{created!.Id}");

        // assert
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var retrieved = await get.Content.ReadFromJsonAsync<OrderItemDto>();
        Assert.Equal(orderId, retrieved!.OrderId);
        Assert.Equal(itemId, retrieved.ItemId);
        Assert.Equal(5, retrieved.Amount);
        Assert.Equal(2.50m, retrieved.UnitPrice);
    }

    [Fact]
    public async Task Post_UnknownOrder_Returns400()
    {
        // arrange
        var itemId = await GetItemIdAsync();
        var orderItem = ValidOrderItem(99999, itemId); // order 99999 does not exist

        // act
        var response = await _client.PostAsJsonAsync("/api/orderitems", orderItem);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_UnknownItem_Returns400()
    {
        // arrange
        var orderId = await CreateOrderAsync();
        var orderItem = ValidOrderItem(orderId, 99999); // item 99999 does not exist

        // act
        var response = await _client.PostAsJsonAsync("/api/orderitems", orderItem);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_AmountZero_Returns400()
    {
        // arrange
        var orderId = await CreateOrderAsync();
        var itemId = await GetItemIdAsync();
        var orderItem = ValidOrderItem(orderId, itemId) with { Amount = 0 }; // the minimum is 1

        // act
        var response = await _client.PostAsJsonAsync("/api/orderitems", orderItem);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_NegativeUnitPrice_Returns400()
    {
        // arrange
        var orderId = await CreateOrderAsync();
        var itemId = await GetItemIdAsync();
        var orderItem = ValidOrderItem(orderId, itemId) with { UnitPrice = -1m }; // the minimum is 0

        // act
        var response = await _client.PostAsJsonAsync("/api/orderitems", orderItem);

        // assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        // act
        var response = await _client.GetAsync("/api/orderitems/99999");

        // assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingOrderItem_Returns200WithUpdatedData()
    {
        // arrange
        var orderId = await CreateOrderAsync();
        var itemId = await GetItemIdAsync();
        var post = await _client.PostAsJsonAsync("/api/orderitems", ValidOrderItem(orderId, itemId));
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<OrderItemDto>();

        var updatedOrderItem = new UpdateOrderItemDto
        {
            Amount = 10,
            UnitPrice = 3.75m
        };

        // act
        var put = await _client.PutAsJsonAsync($"/api/orderitems/{created!.Id}", updatedOrderItem);

        // assert
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var updated = await put.Content.ReadFromJsonAsync<OrderItemDto>();
        Assert.Equal(10, updated!.Amount);
        Assert.Equal(3.75m, updated.UnitPrice);
    }

    [Fact]
    public async Task Put_UnknownId_Returns404()
    {
        // arrange
        var updatedOrderItem = new UpdateOrderItemDto
        {
            Amount = 10,
            UnitPrice = 3.75m
        };

        // act
        var response = await _client.PutAsJsonAsync("/api/orderitems/99999", updatedOrderItem);

        // assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingOrderItem_Returns204_then404()
    {
        // arrange
        var orderId = await CreateOrderAsync();
        var itemId = await GetItemIdAsync();
        var post = await _client.PostAsJsonAsync("/api/orderitems", ValidOrderItem(orderId, itemId));
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<OrderItemDto>();

        // act
        var delete = await _client.DeleteAsync($"/api/orderitems/{created!.Id}");
        var get = await _client.GetAsync($"/api/orderitems/{created.Id}");

        // assert
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404()
    {
        // act
        var response = await _client.DeleteAsync("/api/orderitems/99999");

        // assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}