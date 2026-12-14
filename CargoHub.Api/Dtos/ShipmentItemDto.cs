namespace CargoHub.Api.Models;

using System.ComponentModel.DataAnnotations;

public record ShipmentItemDto
{
    public int Id { get; init; }
    public int ShipmentId { get; init; }
    public int ItemId { get; init; }
    public int Amount { get; init; }
}

public record CreateShipmentItemDto
{
    [Range(1, int.MaxValue)]
    public int ShipmentId { get; init; }
    [Range(1, int.MaxValue)]
    public int ItemId { get; init; }
    [Range(1, int.MaxValue)]
    public int Amount { get; init; }
}

public record UpdateShipmentItemDto
{
    [Range(1, int.MaxValue)]
    public int ShipmentId { get; init; }
    [Range(1, int.MaxValue)]
    public int ItemId { get; init; }
    [Range(1, int.MaxValue)]
    public int Amount { get; init; }
}