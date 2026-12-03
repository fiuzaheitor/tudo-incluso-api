using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Models;

public class Item
{
    public int Id { get; set; }
    public ItemType Type { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public string ShortDescription { get; set; } = "";
    public string Description { get; set; } = "";
    public string Specs { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public int Stock { get; set; }
    public bool Featured { get; set; }
    public bool Active { get; set; } = true;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Review> Reviews { get; set; } = [];
}
