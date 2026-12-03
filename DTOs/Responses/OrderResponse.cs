using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.DTOs.Responses;

public record OrderResponse(
    int Id,
    string Code,
    OrderStatus Status,
    PaymentMethod PaymentMethod,
    ShippingMethod? ShippingMethod,
    decimal Subtotal,
    decimal Shipping,
    decimal Total,
    string ZipCode,
    string Address,
    DateTime CreatedAt,
    List<OrderItemResponse> Items,
    OrderCustomerResponse? Customer);
