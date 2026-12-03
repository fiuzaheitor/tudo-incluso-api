using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int? ItemId { get; set; }
    public Item? Item { get; set; }
    public ItemType Type { get; set; }
    public string Name { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int? RentalDays { get; set; }
    public decimal Total { get; set; }
}
