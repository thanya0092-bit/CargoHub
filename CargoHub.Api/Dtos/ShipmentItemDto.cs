namespace CargoHub.Api.Models;

public record ShipmentItemDto
{
    public int Id {get; init; }
    public int ShipmentId {get; init; }
    public int ItemId {get; init; }
    public int Amount {get; init; }
}

public record CreateShipmentItemDto
{
    public int ShipmentId {get; init; }
    public int ItemId {get; init; }
    public int Amount {get; init; }
}

public record UpdateShipmentItemDto
{
    public int Amount {get; init; }
}