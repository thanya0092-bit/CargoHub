namespace CargoHub.Api.Dtos;

public record TransferDto
{
    public int Id { get; init; }
    public string Reference { get; init; } = string.Empty;
    public int From_Location_Id { get; init; }
    public int To_Location_Id { get; init; }
    public string Transfer_Status { get; init; } = string.Empty;
    public DateTime Created_At { get; init; }
    public DateTime Updated_At { get; init; }
}