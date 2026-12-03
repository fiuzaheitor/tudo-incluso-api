using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Models;

namespace TudoInclusoApi.Mappings;

public record ItemWithRating(Item Item, Category Category, double? Rating, int ReviewCount);

public static class ItemMappings
{
    public static IQueryable<ItemWithRating> WithRating(this IQueryable<Item> query) =>
        query.Select(i => new ItemWithRating(i, i.Category, i.Reviews.Average(r => (double?)r.Rating), i.Reviews.Count));

    public static T ToResponse<T>(this ItemWithRating row) where T : ItemSummaryResponse, new() => new()
    {
        Id = row.Item.Id,
        Type = row.Item.Type,
        Name = row.Item.Name,
        Slug = row.Item.Slug,
        ShortDescription = row.Item.ShortDescription,
        ImageUrl = row.Item.ImageUrl,
        Price = row.Item.Price,
        OldPrice = row.Item.OldPrice,
        Rating = Math.Round(row.Rating ?? 0, 1),
        ReviewCount = row.ReviewCount,
        Featured = row.Item.Featured,
        Stock = row.Item.Stock,
        Category = new CategorySummaryResponse(row.Category.Id, row.Category.Name, row.Category.Slug)
    };

    public static ItemDetailResponse ToDetailResponse(this ItemWithRating row, List<ReviewResponse> reviews) =>
        row.ToResponse<ItemDetailResponse>() with
        {
            Description = row.Item.Description,
            Specs = row.Item.Specs,
            Reviews = reviews
        };

    public static AdminItemResponse ToAdminResponse(this ItemWithRating row) =>
        row.ToResponse<AdminItemResponse>() with
        {
            Description = row.Item.Description,
            Specs = row.Item.Specs,
            Active = row.Item.Active,
            CategoryId = row.Item.CategoryId,
            CreatedAt = row.Item.CreatedAt
        };
}
