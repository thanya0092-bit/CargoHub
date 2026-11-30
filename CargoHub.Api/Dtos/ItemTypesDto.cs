namespace CargoHub.Api.Dtos;

public record ItemTypeDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime Created_At { get; init; }
    public DateTime Updated_At { get; init; }
}