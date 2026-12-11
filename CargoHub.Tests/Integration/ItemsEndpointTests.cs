using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

public class ItemEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;

    public ItemEndpointTests(CargoHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateItemDto ValidItem()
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
            ItemLineId = 1,
            ItemGroupId = 1,
            ItemTypeId = 1,
            SupplierId = 1
        };
    }

    [Fact]
    public async Task Post_ValidItem_Returns201AndCanBeRetrieved()
    {
        var post = await _client.PostAsJsonAsync("/api/items", ValidItem());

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
