using Microsoft.EntityFrameworkCore;
using TudoInclusoApi.Common;
using TudoInclusoApi.Data;
using TudoInclusoApi.DTOs.Queries;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Mappings;
using TudoInclusoApi.Models;
using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Services;

public class ItemService(AppDbContext db)
{
    public async Task<PagedResponse<ItemSummaryResponse>> ListAsync(ItemFilter filter)
    {
        var query = db.Items.AsNoTracking().Where(i => i.Active);
        if (EnumParser.Parse<ItemType>(filter.Type) is { } type) query = query.Where(i => i.Type == type);
        if (!string.IsNullOrWhiteSpace(filter.Category)) query = query.Where(i => i.Category.Slug == filter.Category);
        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var like = filter.Q.ToLikePattern();
            query = query.Where(i =>
                EF.Functions.ILike(i.Name, like) ||
                EF.Functions.ILike(i.ShortDescription, like) ||
                EF.Functions.ILike(i.Description, like));
        }
        if (filter.Offer == true) query = query.Where(i => i.OldPrice != null);
        if (filter.Featured == true) query = query.Where(i => i.Featured);

        return await Sort(query, filter.Sort)
            .ThenBy(i => i.Id)
            .WithRating()
            .ToPagedAsync(filter, row => row.ToResponse<ItemSummaryResponse>());
    }

    public async Task<ItemDetailResponse> GetBySlugAsync(string slug)
    {
        var row = await db.Items.AsNoTracking().Where(i => i.Active && i.Slug == slug).WithRating().FirstOrDefaultAsync()
            ?? throw ApiException.NotFound("Item não encontrado.");

        var reviews = await db.Reviews.AsNoTracking()
            .Where(r => r.ItemId == row.Item.Id)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ReviewResponse(r.Id, r.User.Name, r.Rating, r.Comment, r.CreatedAt))
            .ToListAsync();

        return row.ToDetailResponse(reviews);
    }

    public async Task<PagedResponse<AdminItemResponse>> AdminListAsync(AdminItemFilter filter)
    {
        var query = db.Items.AsNoTracking();
        if (EnumParser.Parse<ItemType>(filter.Type) is { } type) query = query.Where(i => i.Type == type);
        if (!string.IsNullOrWhiteSpace(filter.Q)) query = query.Where(i => EF.Functions.ILike(i.Name, filter.Q.ToLikePattern()));

        return await query
            .OrderByDescending(i => i.CreatedAt).ThenByDescending(i => i.Id)
            .WithRating()
            .ToPagedAsync(filter, row => row.ToAdminResponse());
    }

    public async Task<AdminItemResponse> AdminGetAsync(int id)
    {
        var row = await db.Items.AsNoTracking().Where(i => i.Id == id).WithRating().FirstOrDefaultAsync()
            ?? throw ApiException.NotFound("Item não encontrado.");
        return row.ToAdminResponse();
    }

    public async Task<AdminItemResponse> CreateAsync(ItemRequest request)
    {
        await ValidateAsync(request);
        var item = new Item();
        await ApplyAsync(item, request);
        db.Items.Add(item);
        await db.SaveChangesAsync();
        return await AdminGetAsync(item.Id);
    }

    public async Task<AdminItemResponse> UpdateAsync(int id, ItemRequest request)
    {
        var item = await db.Items.FindAsync(id) ?? throw ApiException.NotFound("Item não encontrado.");
        await ValidateAsync(request);
        await ApplyAsync(item, request);
        await db.SaveChangesAsync();
        return await AdminGetAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        if (await db.Items.Where(i => i.Id == id).ExecuteDeleteAsync() == 0)
            throw ApiException.NotFound("Item não encontrado.");
    }

    private static IOrderedQueryable<Item> Sort(IQueryable<Item> query, string? sort) => sort switch
    {
        "price_asc" => query.OrderBy(i => i.Price),
        "price_desc" => query.OrderByDescending(i => i.Price),
        "rating" => query
            .OrderByDescending(i => i.Reviews.Average(r => (double?)r.Rating) ?? 0)
            .ThenByDescending(i => i.Reviews.Count),
        "newest" => query.OrderByDescending(i => i.CreatedAt),
        _ => query.OrderByDescending(i => i.Featured).ThenByDescending(i => i.OldPrice != null)
    };

    private async Task ValidateAsync(ItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) throw ApiException.BadRequest("Informe o nome.");
        if (string.IsNullOrWhiteSpace(request.ShortDescription)) throw ApiException.BadRequest("Informe a descrição curta.");
        if (!request.ImageUrl.IsValidImageUrl())
            throw ApiException.BadRequest("Informe uma URL de imagem (https://...) ou um caminho começando com /.");
        if (request.Price <= 0) throw ApiException.BadRequest("O preço precisa ser maior que zero.");
        if (request.OldPrice is not null && request.OldPrice <= request.Price)
            throw ApiException.BadRequest("O preço antigo precisa ser maior que o preço atual.");
        if (request.Stock < 0) throw ApiException.BadRequest("O estoque não pode ser negativo.");

        var category = await db.Categories.FindAsync(request.CategoryId) ?? throw ApiException.BadRequest("Categoria não encontrada.");
        if (category.Type != request.Type) throw ApiException.BadRequest("A categoria escolhida pertence a outro tipo de item.");
    }

    private async Task ApplyAsync(Item item, ItemRequest request)
    {
        var name = request.Name!.Trim();
        if (item.Name != name || item.Slug == "") item.Slug = await CreateSlugAsync(name, item.Id);

        item.Type = request.Type;
        item.Name = name;
        item.ShortDescription = request.ShortDescription!.Trim();
        item.Description = request.Description?.Trim() ?? "";
        item.Specs = request.Specs?.Trim() ?? "";
        item.ImageUrl = request.ImageUrl!.Trim();
        item.Price = request.Price;
        item.OldPrice = request.OldPrice;
        item.Stock = request.Stock;
        item.Featured = request.Featured;
        item.Active = request.Active;
        item.CategoryId = request.CategoryId;
    }

    private async Task<string> CreateSlugAsync(string name, int itemId)
    {
        var baseSlug = SlugGenerator.Create(name);
        var slug = baseSlug;
        for (var suffix = 2; await db.Items.AnyAsync(i => i.Slug == slug && i.Id != itemId); suffix++)
            slug = $"{baseSlug}-{suffix}";
        return slug;
    }
}
