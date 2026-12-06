namespace CargoHub.Api.Models;

public class OrderItem : IEntity
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    public int Amount { get; set; }
    public decimal UnitPrice { get; set; }
}