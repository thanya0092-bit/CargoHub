using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Integration tests for ItemType. Each request goes through the
/// controller, service, repository and database.
/// </summary>
public class ItemTypeEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;

    public ItemTypeEndpointTests(CargoHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateItemTypeDto ValidItemType()
    {
        return new CreateItemTypeDto
        {
            Name = "Test ItemType",
            Description = "Created for integration tests"
        };
    }

    [Fact]
    public async Task Post_EmptyName_Returns400()
    {
        var itemType = ValidItemType() with { Name = "" };
        var post = await _client.PostAsJsonAsync("/api/itemtypes", itemType);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }

    [Fact]
    public async Task Post_DescriptionTooLong_Returns400()
    {
        var itemType = ValidItemType() with { Description = new string('x', 201) };
        var post = await _client.PostAsJsonAsync("/api/itemtypes", itemType);

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }

    [Fact]
    public async Task Post_ValidItemType_Returns201AndCanBeRetrieved()
    {
        var post = await _client.PostAsJsonAsync("/api/itemtypes", ValidItemType());

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<ItemTypeDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/itemtypes/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var fetched = await get.Content.ReadFromJsonAsync<ItemTypeDto>();
        Assert.Equal("Test ItemType", fetched!.Name);
        Assert.Equal("Created for integration tests", fetched.Description);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var get = await _client.GetAsync($"/api/itemtypes/999999999");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingItemType_Returns200WithUpdatedData()
    {
        var post = await _client.PostAsJsonAsync("/api/itemtypes", ValidItemType());

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<ItemTypeDto>();
        Assert.NotNull(created);

        var updatedItemType = new UpdateItemTypeDto
        {
            Name = "Updated ItemType",
            Description = "Updated description"
        };

        var put = await _client.PutAsJsonAsync($"/api/itemtypes/{created!.Id}", updatedItemType);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var updated = await put.Content.ReadFromJsonAsync<ItemTypeDto>();
        Assert.Equal("Updated ItemType", updated!.Name);
        Assert.Equal("Updated description", updated.Description);
    }

    [Fact]
    public async Task Put_EmptyName_Returns400()
    {
        var post = await _client.PostAsJsonAsync("/api/itemtypes", ValidItemType());

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<ItemTypeDto>();
        Assert.NotNull(created);

        var updatedItemType = new UpdateItemTypeDto
        {
            Name = "",
            Description = "Updated description"
        };

        var put = await _client.PutAsJsonAsync($"/api/itemtypes/{created!.Id}", updatedItemType);

        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingItemType_Returns204_then404()
    {
        var post = await _client.PostAsJsonAsync("/api/itemtypes", ValidItemType());

        var postBody = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, postBody);
        var created = await post.Content.ReadFromJsonAsync<ItemTypeDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/itemtypes/{created!.Id}");
        var get = await _client.GetAsync($"/api/itemtypes/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404()
    {
        var delete = await _client.DeleteAsync($"/api/itemtypes/999999999");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}