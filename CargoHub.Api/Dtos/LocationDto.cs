namespace CargoHub.Api.Dtos;
using System.ComponentModel.DataAnnotations;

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
    [Range(1, int.MaxValue)]
    public int WarehouseId {get; init; }
    [Required]
    [StringLength(50)]
    public string Code {get; init; } = string.Empty;
    [Required]
    [StringLength(100)]
    public string Name {get; init; } = string.Empty;
}

public record UpdateLocationDto
{
    [Range(1, int.MaxValue)]
    public int WarehouseId {get; init; }
    [Required]
    [StringLength(50)]
    public string Code {get; init; } = string.Empty;
    [Required]
    [StringLength(100)]
    public string Name {get; init; } = string.Empty;
}