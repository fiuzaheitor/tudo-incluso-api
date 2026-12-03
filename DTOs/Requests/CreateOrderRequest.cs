using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.DTOs.Requests;

public record CreateOrderRequest(
    List<CartItemRequest>? Items,
    string? ZipCode,
    string? Address,
    ShippingMethod? ShippingMethod,
    PaymentMethod? PaymentMethod);
