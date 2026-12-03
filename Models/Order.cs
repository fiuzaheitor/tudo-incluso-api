using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public OrderStatus Status { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public ShippingMethod? ShippingMethod { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Shipping { get; set; }
    public decimal Total { get; set; }
    public string ZipCode { get; set; } = "";
    public string Address { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<OrderItem> Items { get; set; } = [];
}
