using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Models;

namespace TudoInclusoApi.Mappings;

public static class BannerMappings
{
    public static BannerResponse ToResponse(this Banner banner) => new(
        banner.Id, banner.Title, banner.Subtitle, banner.ImageUrl,
        banner.CtaLabel, banner.CtaHref, banner.Active, banner.SortOrder);
}
