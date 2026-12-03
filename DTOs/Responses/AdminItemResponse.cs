namespace TudoInclusoApi.DTOs.Responses;

public record AdminItemResponse : ItemSummaryResponse
{
    public string Description { get; init; } = "";
    public string Specs { get; init; } = "";
    public bool Active { get; init; }
    public int CategoryId { get; init; }
    public DateTime CreatedAt { get; init; }
}
