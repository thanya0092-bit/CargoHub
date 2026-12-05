using System.ComponentModel.DataAnnotations;

namespace CargoHub.Api.Dtos;

public record ClientDto
{
    public int Id { get; init; }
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

public record CreateClientDto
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
    public string ContactPhone { get; init; } = string.Empty;

    [Required]
    public string ContactEmail { get; init; } = string.Empty;
}

public record UpdateClientDto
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
    public string ContactPhone { get; init; } = string.Empty;

    [Required]
    public string ContactEmail { get; init; } = string.Empty;
}