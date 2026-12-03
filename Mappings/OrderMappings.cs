using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Models;

namespace TudoInclusoApi.Mappings;

public static class OrderMappings
{
    public static string ToOrderCode(this int orderId) => $"TI-{orderId:D6}";

    public static OrderResponse ToResponse(this Order order, bool includeCustomer = false) => new(
        order.Id,
        order.Id.ToOrderCode(),
        order.Status,
        order.PaymentMethod,
        order.ShippingMethod,
        order.Subtotal,
        order.Shipping,
        order.Total,
        order.ZipCode,
        order.Address,
        order.CreatedAt,
        order.Items.OrderBy(i => i.Id).Select(ToResponse).ToList(),
        includeCustomer ? new OrderCustomerResponse(order.User.Id, order.User.Name, order.User.Email) : null);

    private static OrderItemResponse ToResponse(OrderItem item) => new(
        item.Id, item.ItemId, item.Type, item.Name, item.ImageUrl,
        item.UnitPrice, item.Quantity, item.RentalDays, item.Total);
}
