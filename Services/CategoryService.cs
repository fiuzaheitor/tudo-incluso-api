using Microsoft.EntityFrameworkCore;
using TudoInclusoApi.Common;
using TudoInclusoApi.Data;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Models;
using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Services;

public class CategoryService(AppDbContext db)
{
    public async Task<List<CategoryResponse>> ListAsync(string? type)
    {
        var query = db.Categories.AsNoTracking();
        if (EnumParser.Parse<ItemType>(type) is { } itemType) query = query.Where(c => c.Type == itemType);

        return await query
            .OrderBy(c => c.Type).ThenBy(c => c.Id)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Slug, c.Type, c.Icon, c.Items.Count(i => i.Active)))
            .ToListAsync();
    }

    public async Task<List<CategoryResponse>> ListAllAsync() =>
        await db.Categories.AsNoTracking()
            .OrderBy(c => c.Type).ThenBy(c => c.Name)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Slug, c.Type, c.Icon, c.Items.Count))
            .ToListAsync();

    public async Task<CategoryResponse> CreateAsync(CategoryRequest request)
    {
        Validate(request);
        var category = new Category
        {
            Name = request.Name!.Trim(),
            Type = request.Type,
            Icon = request.Icon!.Trim(),
            Slug = await CreateSlugAsync(request, null)
        };
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return ToResponse(category, 0);
    }

    public async Task<CategoryResponse> UpdateAsync(int id, CategoryRequest request)
    {
        var category = await db.Categories.FindAsync(id) ?? throw ApiException.NotFound("Categoria não encontrada.");
        Validate(request);
        var itemCount = await db.Items.CountAsync(i => i.CategoryId == id);
        if (category.Type != request.Type && itemCount > 0)
            throw ApiException.Conflict("Não é possível mudar o tipo de uma categoria que tem itens.");

        category.Name = request.Name!.Trim();
        category.Type = request.Type;
        category.Icon = request.Icon!.Trim();
        category.Slug = await CreateSlugAsync(request, id);
        await db.SaveChangesAsync();
        return ToResponse(category, itemCount);
    }

    public async Task DeleteAsync(int id)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == id)) throw ApiException.NotFound("Categoria não encontrada.");
        if (await db.Items.AnyAsync(i => i.CategoryId == id))
            throw ApiException.Conflict("Esta categoria tem itens. Mova ou exclua os itens antes de excluí-la.");

        await db.Categories.Where(c => c.Id == id).ExecuteDeleteAsync();
    }

    public static string TypeSlug(ItemType type) => type switch
    {
        ItemType.Service => "servicos",
        ItemType.Rental => "locacao",
        _ => "produtos"
    };

    private static void Validate(CategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) throw ApiException.BadRequest("Informe o nome da categoria.");
        if (string.IsNullOrWhiteSpace(request.Icon)) throw ApiException.BadRequest("Informe o ícone da categoria.");
    }

    private async Task<string> CreateSlugAsync(CategoryRequest request, int? exceptId)
    {
        var baseSlug = SlugGenerator.Create(request.Name!);
        var slug = baseSlug;
        for (var attempt = 1; await db.Categories.AnyAsync(c => c.Slug == slug && c.Id != exceptId); attempt++)
            slug = attempt == 1 ? $"{baseSlug}-{TypeSlug(request.Type)}" : $"{baseSlug}-{TypeSlug(request.Type)}-{attempt}";
        return slug;
    }

    private static CategoryResponse ToResponse(Category category, int itemCount) =>
        new(category.Id, category.Name, category.Slug, category.Type, category.Icon, itemCount);
}
