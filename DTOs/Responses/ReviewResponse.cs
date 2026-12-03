namespace TudoInclusoApi.DTOs.Responses;

public record ReviewResponse(int Id, string UserName, int Rating, string Comment, DateTime CreatedAt);
