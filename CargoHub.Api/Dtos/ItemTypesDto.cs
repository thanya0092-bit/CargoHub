using System.ComponentModel.DataAnnotations;

namespace CargoHub.Api.Dtos;

public record ItemTypeDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record CreateItemTypeDto
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(200)]
    public string Description { get; init; } = string.Empty;
}

public record UpdateItemTypeDto
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(200)]
    public string Description { get; init; } = string.Empty;
}