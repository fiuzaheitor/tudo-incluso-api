namespace TudoInclusoApi.DTOs.Responses;

public record AdminReviewResponse(
    int Id,
    string UserName,
    int Rating,
    string Comment,
    DateTime CreatedAt,
    int ItemId,
    string ItemName,
    string ItemSlug);
