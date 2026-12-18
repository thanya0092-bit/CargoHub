using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

public class ItemGroupsEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;

    public ItemGroupsEndpointTests(CargoHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateItemGroupDto ValidItemGroup()
    {
        return new CreateItemGroupDto
        {
            Name = "Computers",
            Description = "Computer products"
        };
    }

    [Fact]
    public async Task Post_ValidItemGroup_Returns201AndCanBeRetrieved()
    {
        var post = await _client.PostAsJsonAsync("/api/itemgroups", ValidItemGroup());

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<ItemGroupDto>();

        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/itemgroups/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var retrieved = await get.Content.ReadFromJsonAsync<ItemGroupDto>();

        Assert.NotNull(retrieved);
        Assert.Equal("Computers", retrieved.Name);
        Assert.Equal("Computer products", retrieved.Description);
    }

    [Fact]
    public async Task GetAll_Returns200AndContainsCreatedItemGroup()
    {
        var post = await _client.PostAsJsonAsync("/api/itemgroups", ValidItemGroup());

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<ItemGroupDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync("/api/itemgroups");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var itemGroups = await get.Content.ReadFromJsonAsync<List<ItemGroupDto>>();

        Assert.NotNull(itemGroups);
        Assert.Contains(itemGroups, itemGroup => itemGroup.Id == created.Id);
    }

    [Fact]
    public async Task Post_InvalidItemGroup_Returns400()
    {
        var itemGroup = new CreateItemGroupDto
        {
            Name = "",
            Description = "Computer products"
        };

        var response = await _client.PostAsJsonAsync("/api/itemgroups", itemGroup);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_UnknownId_Returns404()
    {
        var response = await _client.GetAsync("/api/itemgroups/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_ExistingItemGroup_Returns200WithUpdatedData()
    {
        var post = await _client.PostAsJsonAsync("/api/itemgroups", ValidItemGroup());

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<ItemGroupDto>();
        Assert.NotNull(created);

        var updatedItemGroup = new UpdateItemGroupDto
        {
            Name = "Updated Computers",
            Description = "Updated computer products"
        };

        var put = await _client.PutAsJsonAsync(
            $"/api/itemgroups/{created.Id}", updatedItemGroup);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        var updated = await put.Content.ReadFromJsonAsync<ItemGroupDto>();

        Assert.NotNull(updated);
        Assert.Equal("Updated Computers", updated.Name);
        Assert.Equal("Updated computer products", updated.Description);
    }

    [Fact]
    public async Task Put_UnknownId_Returns404()
    {
        var updatedItemGroup = new UpdateItemGroupDto
        {
            Name = "Updated Computers",
            Description = "Updated computer products"
        };

        var response = await _client.PutAsJsonAsync(
            "/api/itemgroups/99999", updatedItemGroup);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingItemGroup_Returns204AndThen404()
    {
        var post = await _client.PostAsJsonAsync("/api/itemgroups", ValidItemGroup());

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content.ReadFromJsonAsync<ItemGroupDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/itemgroups/{created.Id}");
        var get = await _client.GetAsync($"/api/itemgroups/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }
}
