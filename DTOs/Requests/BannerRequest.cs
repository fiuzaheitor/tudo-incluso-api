namespace TudoInclusoApi.DTOs.Requests;

public record BannerRequest(
    string? Title,
    string? Subtitle,
    string? ImageUrl,
    string? CtaLabel,
    string? CtaHref,
    bool Active,
    int SortOrder);
