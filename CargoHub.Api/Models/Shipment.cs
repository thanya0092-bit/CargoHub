namespace CargoHub.Api.Models;

public class Shipment : IEntity
{
    public int Id { get; set; }
    public string Reference { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public DateTime ShipmentDate { get; set; }
    public string ShipmentType { get; set; } = string.Empty;
    public string ShipmentStatus { get; set; } = string.Empty;
    public string? CarrierName { get; set; }
    public string? ShippingMethod { get; set; }
    public string? PaymentType { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
