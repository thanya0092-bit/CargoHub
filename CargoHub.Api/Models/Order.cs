namespace CargoHub.Api.Models;

public class Order : IEntity
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public DateTime RequestDate { get; set; }
    public string Reference { get; set; } = string.Empty;
    public string CustomerPoNumber { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public string? ShippingNotes { get; set; }
    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    public int? ShipToClientId { get; set; }
    public Client? ShipToClient { get; set; }
    public int? BillToClientId { get; set; }
    public Client? BillToClient { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
