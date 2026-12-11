using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

public class ItemLinesEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;

    public ItemLinesEndpointTests(CargoHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateItemLineDto ValidItemLine()
    {
        return new CreateItemLineDto
        {
            Name = "Electronics",
            Description = "Electronic products"
        };
    }

    [Fact]
    public async Task Post_ValidItemLine_Returns201AndCanBeRetrieved()
    {
        var post = await _client.PostAsJsonAsync("/api/itemlines", ValidItemLine());

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<ItemLineDto>();

        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/itemlines/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var retrieved = await get.Content.ReadFromJsonAsync<ItemLineDto>();

        Assert.NotNull(retrieved);
        Assert.Equal("Electronics", retrieved.Name);
        Assert.Equal("Electronic products", retrieved.Description);
    }

    [Fact]
    public async Task GetAll_Returns200AndContainsCreatedItemLine()
    {
        var post = await _client.PostAsJsonAsync("/api/itemlines", ValidItemLine());

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<ItemLineDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync("/api/itemlines");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var itemLines = await get.Content.ReadFromJsonAsync<List<ItemLineDto>>();

        Assert.NotNull(itemLines);
        Assert.Contains(itemLines, itemLine => itemLine.Id == created.Id);
    }

    [Fact]
    public async Task Post_InvalidItemLine_Returns400()
    {
        var itemLine = new CreateItemLineDto
        {
            Name = "",
            Description = "Electronic products"
        };

        var response = await _client.PostAsJsonAsync("/api/itemlines", itemLine);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var response = await _client.GetAsync("/api/itemlines/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingItemLine_Returns200WithUpdatedData()
    {
        var post = await _client.PostAsJsonAsync("/api/itemlines", ValidItemLine());

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<ItemLineDto>();
        Assert.NotNull(created);

        var updatedItemLine = new UpdateItemLineDto
        {
            Name = "Updated Electronics",
            Description = "Updated electronic products"
        };

        var put = await _client.PutAsJsonAsync(
            $"/api/itemlines/{created.Id}", updatedItemLine);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var updated = await put.Content.ReadFromJsonAsync<ItemLineDto>();

        Assert.NotNull(updated);
        Assert.Equal("Updated Electronics", updated.Name);
        Assert.Equal("Updated electronic products", updated.Description);
    }

    [Fact]
    public async Task Put_UnknownId_Returns404()
    {
        var updatedItemLine = new UpdateItemLineDto
        {
            Name = "Updated Electronics",
            Description = "Updated electronic products"
        };

        var response = await _client.PutAsJsonAsync(
            "/api/itemlines/99999", updatedItemLine);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingItemLine_Returns204AndThen404()
    {
        var post = await _client.PostAsJsonAsync("/api/itemlines", ValidItemLine());

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<ItemLineDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/itemlines/{created.Id}");
        var get = await _client.GetAsync($"/api/itemlines/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }
}
