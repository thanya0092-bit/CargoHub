using System.ComponentModel.DataAnnotations;

namespace CargoHub.Api.Dtos;

public record WarehouseDto
{
    public int Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string ZipCode { get; init; } = string.Empty;
    public string Province { get; init; } = string.Empty;
    public string Country { get; init; } = string.Empty;
    public string ContactName { get; init; } = string.Empty;
    public string ContactPhone { get; init; } = string.Empty;
    public string ContactEmail { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record CreateWarehouseDto
{
    [Required, StringLength(20)]
    public string Code { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Address { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; init; } = string.Empty;

    [Required, StringLength(20)]
    public string ZipCode { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Province { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Country { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string ContactName { get; init; } = string.Empty;

    [Required]
    public string ContactPhone { get; init; } = string.Empty;

    [Required, EmailAddress]
    public string ContactEmail { get; init; } = string.Empty;
}

public record UpdateWarehouseDto
{
    [Required, StringLength(20)]
    public string Code { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Address { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; init; } = string.Empty;

    [Required, StringLength(20)]
    public string ZipCode { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Province { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Country { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string ContactName { get; init; } = string.Empty;

    [Required]
    public string ContactPhone { get; init; } = string.Empty;

    [Required, EmailAddress]
    public string ContactEmail { get; init; } = string.Empty;
}