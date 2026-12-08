namespace CargoHub.Api.Dtos;

using System.ComponentModel.DataAnnotations;

public record ShipmentDto
{
    public int Id { get; init; }
    public string Reference { get; init; } = string.Empty;
    public int OrderId { get; init; }
    public DateTime ShipmentDate { get; init; }
    public string ShipmentType { get; init; } = string.Empty;
    public string ShipmentStatus { get; init; } = string.Empty;
    public string? CarrierName { get; init; }
    public string? ShippingMethod { get; init; }
    public string? PaymentType { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record CreateShipmentDto
{
    [Required, StringLength(50)]
    public string Reference { get; init; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int OrderId { get; init; }
    public DateTime ShipmentDate { get; init; }
    [Required, AllowedValues("Incoming", "Outgoing")]
    public string ShipmentType { get; init; } = string.Empty;

    [Required, AllowedValues("Scheduled", "Transit", "Delivered")]
    public string? ShipmentStatus { get; init; } = string.Empty;
    [StringLength(100)]
    public string? CarrierName { get; init; }
    [StringLength(100)]
    public string? ShippingMethod { get; init; }
    [StringLength(100)]
    public string? PaymentType { get; init; }
}

public record UpdateShipmentDto
{
    [Required, StringLength(50)]
    public string Reference { get; init; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int OrderId { get; init; }
    public DateTime ShipmentDate { get; init; }
    [Required, AllowedValues("Incoming", "Outgoing")]
    public string ShipmentType { get; init; } = string.Empty;
    [Required, AllowedValues("Scheduled", "Transit", "Delivered")]
    public string? ShipmentStatus { get; init; } = string.Empty;
    [StringLength(100)]
    public string? CarrierName { get; init; }
    [StringLength(100)]
    public string? ShippingMethod { get; init; }
    [StringLength(100)]
    public string? PaymentType { get; init; }
}
