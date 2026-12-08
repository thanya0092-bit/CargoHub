using Microsoft.AspNetCore.Components.Routing;

namespace CargoHub.Api.Models;

public class Inventory : IEntity
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;
    public int QuantityOnHand { get; set; }
    public int QuantityExpected { get; set; }
    public int QuantityOrdered { get; set; }
    public int QuantityAllocated { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

