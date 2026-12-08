namespace CargoHub.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public record InventoryDto
{
    public int Id { get; init; }
    public int ItemId { get; init; }
    public int LocationId { get; init; }
    public int QuantityOnHand { get; init; }
    public int QuantityExpected { get; init; }
    public int QuantityOrdered { get; init; }
    public int QuantityAllocated { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record CreateInventoryDto
{
    [Range(1, int.MaxValue)]
    public int ItemId { get; init; }
    [Range(1, int.MaxValue)]
    public int LocationId { get; init; }
    [Range(0, int.MaxValue)]
    public int QuantityOnHand { get; init; }
    [Range(0, int.MaxValue)]
    public int QuantityExpected { get; init; }
    [Range(0, int.MaxValue)]
    public int QuantityOrdered { get; init; }
    [Range(0, int.MaxValue)]
    public int QuantityAllocated { get; init; }
}

public record UpdateInventoryDto
{
    [Range(1, int.MaxValue)]
    public int ItemId { get; init; }
    [Range(1, int.MaxValue)]
    public int LocationId { get; init; }
    [Range(0, int.MaxValue)]
    public int QuantityOnHand { get; init; }
    [Range(0, int.MaxValue)]
    public int QuantityExpected { get; init; }
    [Range(0, int.MaxValue)]
    public int QuantityOrdered { get; init; }
    [Range(0, int.MaxValue)]
    public int QuantityAllocated { get; init; }
}

public record InventoryTotalsDto
{
    public int TotalExpected { get; init; }
    public int TotalOrdered { get; init; }
    public int TotalAllocated { get; init; }
    public int TotalAvailable { get; init; }
}