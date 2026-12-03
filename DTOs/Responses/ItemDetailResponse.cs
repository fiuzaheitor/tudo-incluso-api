namespace TudoInclusoApi.DTOs.Responses;

public record ItemDetailResponse : ItemSummaryResponse
{
    public string Description { get; init; } = "";
    public string Specs { get; init; } = "";
    public List<ReviewResponse> Reviews { get; init; } = [];
}
