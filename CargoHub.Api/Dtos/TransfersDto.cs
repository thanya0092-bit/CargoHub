namespace CargoHub.Api.Dtos;

public record TransferDto
{
    public int Id { get; init; }
    public string Reference { get; init; } = string.Empty;
    public int FromLocationId { get; init; }
    public int ToLocationId { get; init; }
    public string TransferStatus { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}