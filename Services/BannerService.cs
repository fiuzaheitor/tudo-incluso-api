using Microsoft.EntityFrameworkCore;
using TudoInclusoApi.Common;
using TudoInclusoApi.Data;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Mappings;
using TudoInclusoApi.Models;

namespace TudoInclusoApi.Services;

public class BannerService(AppDbContext db)
{
    public async Task<List<BannerResponse>> ListActiveAsync() =>
        (await db.Banners.AsNoTracking().Where(b => b.Active).OrderBy(b => b.SortOrder).ThenBy(b => b.Id).ToListAsync())
            .Select(b => b.ToResponse()).ToList();

    public async Task<List<BannerResponse>> ListAllAsync() =>
        (await db.Banners.AsNoTracking().OrderBy(b => b.SortOrder).ThenBy(b => b.Id).ToListAsync())
            .Select(b => b.ToResponse()).ToList();

    public async Task<BannerResponse> CreateAsync(BannerRequest request)
    {
        Validate(request);
        var banner = new Banner();
        Apply(banner, request);
        db.Banners.Add(banner);
        await db.SaveChangesAsync();
        return banner.ToResponse();
    }

    public async Task<BannerResponse> UpdateAsync(int id, BannerRequest request)
    {
        var banner = await db.Banners.FindAsync(id) ?? throw ApiException.NotFound("Banner não encontrado.");
        Validate(request);
        Apply(banner, request);
        await db.SaveChangesAsync();
        return banner.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        if (await db.Banners.Where(b => b.Id == id).ExecuteDeleteAsync() == 0)
            throw ApiException.NotFound("Banner não encontrado.");
    }

    private static void Validate(BannerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title)) throw ApiException.BadRequest("Informe o título do banner.");
        if (!request.ImageUrl.IsValidImageUrl())
            throw ApiException.BadRequest("Informe uma URL de imagem (https://...) ou um caminho começando com /.");
    }

    private static void Apply(Banner banner, BannerRequest request)
    {
        banner.Title = request.Title!.Trim();
        banner.Subtitle = request.Subtitle?.Trim() ?? "";
        banner.ImageUrl = request.ImageUrl!.Trim();
        banner.CtaLabel = request.CtaLabel?.Trim() ?? "";
        banner.CtaHref = request.CtaHref?.Trim() ?? "";
        banner.Active = request.Active;
        banner.SortOrder = request.SortOrder;
    }
}
