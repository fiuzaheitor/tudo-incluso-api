namespace TudoInclusoApi.DTOs.Requests;

public record CartItemRequest(int ItemId, int Quantity, int? RentalDays);
