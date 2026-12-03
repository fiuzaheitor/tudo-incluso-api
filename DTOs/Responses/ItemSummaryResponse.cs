using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.DTOs.Responses;

public record ItemSummaryResponse
{
    public int Id { get; init; }
    public ItemType Type { get; init; }
    public string Name { get; init; } = "";
    public string Slug { get; init; } = "";
    public string ShortDescription { get; init; } = "";
    public string ImageUrl { get; init; } = "";
    public decimal Price { get; init; }
    public decimal? OldPrice { get; init; }
    public double Rating { get; init; }
    public int ReviewCount { get; init; }
    public bool Featured { get; init; }
    public int Stock { get; init; }
    public CategorySummaryResponse Category { get; init; } = null!;
}
