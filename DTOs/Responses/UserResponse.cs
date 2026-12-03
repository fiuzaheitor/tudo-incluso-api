using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.DTOs.Responses;

public record UserResponse(
    int Id,
    string Name,
    string Email,
    string? Phone,
    Role Role,
    string? ZipCode,
    string? Address,
    string? City,
    string? State,
    DateTime CreatedAt);
