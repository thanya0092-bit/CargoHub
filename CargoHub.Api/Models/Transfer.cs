namespace CargoHub.Api.Models;

public class Transfer : IEntity
{
    public int Id { get; set; }
    public string Reference { get; set; } = string.Empty;
    public int FromLocationId { get; set; }
    public Location FromLocation { get; set; } = null!;
    public int ToLocationId { get; set; }
    public Location ToLocation { get; set; } = null!;
    public string TransferStatus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}