namespace CargoHub.Api.Dtos;

public record LocationDto
{
    public int Id {get; init; }
    public int WarehouseId {get; init; }
    public string Code {get; init; } = string.Empty;
    public string Name {get; init; } = string.Empty;
    public DateTime CreatedAt {get; init; }
    public DateTime UpdatedAt {get; init; }
}

public record CreateLocationDto
{
    public int WarehouseId {get; init; }
    public string Code {get; init; } = string.Empty;
    public string Name {get; init; } = string.Empty;
}

public record UpdateLocationDto
{
    public int WarehouseId {get; init; }
    public string Code {get; init; } = string.Empty;
    public string Name {get; init; } = string.Empty;
}