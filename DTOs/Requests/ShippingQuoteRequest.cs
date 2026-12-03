namespace TudoInclusoApi.DTOs.Requests;

public record ShippingQuoteRequest(string? ZipCode, List<CartItemRequest>? Items);
