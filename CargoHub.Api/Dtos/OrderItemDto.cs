namespace CargoHub.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public record OrderItemDto
{
    public int Id { get; init; }
    public int OrderId { get; init; }
    public int ItemId { get; init; }
    public int Amount { get; init; }
    public decimal UnitPrice { get; init; }
}

public record CreateOrderItemDto
{
    /// <summary>Id van de order waar dit item bij hoort.</summary>
    [Range(1, int.MaxValue)]
    public int OrderId { get; init; }

    [Range(1, int.MaxValue)]
    public int ItemId { get; init; }

    [Range(1, int.MaxValue)]
    public int Amount { get; init; }

    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; init; }
}
public record UpdateOrderItemDto
{
    [Range(1, int.MaxValue)]
    public int Amount { get; init; }

    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; init; }
}