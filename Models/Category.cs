using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public ItemType Type { get; set; }
    public string Icon { get; set; } = "";
    public List<Item> Items { get; set; } = [];
}
