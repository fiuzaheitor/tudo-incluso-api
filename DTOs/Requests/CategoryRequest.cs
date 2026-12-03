using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.DTOs.Requests;

public record CategoryRequest(string? Name, ItemType Type, string? Icon);
