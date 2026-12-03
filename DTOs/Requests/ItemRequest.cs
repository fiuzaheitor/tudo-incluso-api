using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.DTOs.Requests;

public record ItemRequest(
    ItemType Type,
    string? Name,
    string? ShortDescription,
    string? Description,
    string? Specs,
    string? ImageUrl,
    decimal Price,
    decimal? OldPrice,
    int Stock,
    bool Featured,
    bool Active,
    int CategoryId);
