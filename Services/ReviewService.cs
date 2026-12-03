using Microsoft.EntityFrameworkCore;
using TudoInclusoApi.Common;
using TudoInclusoApi.Data;
using TudoInclusoApi.DTOs.Queries;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Models;

namespace TudoInclusoApi.Services;

public class ReviewService(AppDbContext db)
{
    public async Task<ReviewResponse> SaveAsync(int itemId, int userId, ReviewRequest request)
    {
        if (request.Rating is < 1 or > 5) throw ApiException.BadRequest("A nota vai de 1 a 5.");
        var comment = request.Comment?.Trim() ?? "";
        if (comment.Length > 1000) throw ApiException.BadRequest("O comentário pode ter até 1000 caracteres.");
        if (!await db.Items.AnyAsync(i => i.Id == itemId && i.Active)) throw ApiException.NotFound("Item não encontrado.");

        var review = await db.Reviews.Include(r => r.User).FirstOrDefaultAsync(r => r.ItemId == itemId && r.UserId == userId);
        if (review is null)
        {
            review = new Review { ItemId = itemId, UserId = userId, User = (await db.Users.FindAsync(userId))! };
            db.Reviews.Add(review);
        }

        review.Rating = request.Rating;
        review.Comment = comment;
        review.CreatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return new ReviewResponse(review.Id, review.User.Name, review.Rating, review.Comment, review.CreatedAt);
    }

    public async Task<PagedResponse<AdminReviewResponse>> AdminListAsync(PageQuery paging) =>
        await db.Reviews.AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new AdminReviewResponse(r.Id, r.User.Name, r.Rating, r.Comment, r.CreatedAt, r.ItemId, r.Item.Name, r.Item.Slug))
            .ToPagedAsync(paging, review => review);

    public async Task DeleteAsync(int id)
    {
        if (await db.Reviews.Where(r => r.Id == id).ExecuteDeleteAsync() == 0)
            throw ApiException.NotFound("Avaliação não encontrada.");
    }
}
