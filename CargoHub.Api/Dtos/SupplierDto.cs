using System.ComponentModel.DataAnnotations;

namespace CargoHub.Api.Dtos;

public record SupplierDto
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
    public string PhoneNumber { get; init; } = string.Empty;
    public string Reference { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public record CreateSupplierDto
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Address { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; init; } = string.Empty;

    [Required, StringLength(6)]
    public string ZipCode { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Province { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Country { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string ContactName { get; init; } = string.Empty;

    [Required]
    public string PhoneNumber { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Reference { get; init; } = string.Empty;
}

public record UpdateSupplierDto
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Address { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; init; } = string.Empty;

    [Required, StringLength(6)]
    public string ZipCode { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Province { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Country { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string ContactName { get; init; } = string.Empty;

    [Required]
    public string PhoneNumber { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Reference { get; init; } = string.Empty;
}
