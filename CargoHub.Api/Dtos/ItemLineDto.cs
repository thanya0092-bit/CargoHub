namespace CargoHub.Api.Dtos;

public record ItemLineDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public record CreateItemLineDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public record UpdateItemLineDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}