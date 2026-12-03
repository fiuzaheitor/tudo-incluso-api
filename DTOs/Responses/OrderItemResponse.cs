using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.DTOs.Responses;

public record OrderItemResponse(
    int Id,
    int? ItemId,
    ItemType Type,
    string Name,
    string ImageUrl,
    decimal UnitPrice,
    int Quantity,
    int? RentalDays,
    decimal Total);
