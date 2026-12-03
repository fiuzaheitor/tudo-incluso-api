using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.DTOs.Responses;

public record CustomerResponse(
    int Id,
    string Name,
    string Email,
    string? Phone,
    Role Role,
    DateTime CreatedAt,
    int OrdersCount,
    decimal TotalSpent);
