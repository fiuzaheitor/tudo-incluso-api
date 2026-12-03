namespace TudoInclusoApi.DTOs.Responses;

public record BannerResponse(
    int Id,
    string Title,
    string Subtitle,
    string ImageUrl,
    string CtaLabel,
    string CtaHref,
    bool Active,
    int SortOrder);
