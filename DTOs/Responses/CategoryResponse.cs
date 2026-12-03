using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.DTOs.Responses;

public record CategoryResponse(int Id, string Name, string Slug, ItemType Type, string Icon, int ItemCount);
