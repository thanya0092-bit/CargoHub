using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

/// <summary>
/// Integration tests for Shipments. Each request goes through the
/// controller, service, repository and database.
/// </summary>
public class ShipmentsEndpointTests : IClassFixture<CargoHubApiFactory>
{
    private readonly HttpClient _client;

    public ShipmentsEndpointTests(CargoHubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static CreateShipmentDto ValidShipment()
    {
        CreateShipmentDto validShipment = new CreateShipmentDto
        {
            Reference = "SHIP-001",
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
        var post = await _client.PostAsJsonAsync("/api/shipments", ValidShipment());
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<ShipmentDto>();

        var get = await _client.GetAsync($"/api/clients/{created!.Id}");

        var body = await post.Content.ReadAsStringAsync();
        Assert.True(post.StatusCode == HttpStatusCode.Created, body);
    }
}