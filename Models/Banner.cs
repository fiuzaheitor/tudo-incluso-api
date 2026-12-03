namespace TudoInclusoApi.Models;

public class Banner
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Subtitle { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public string CtaLabel { get; set; } = "";
    public string CtaHref { get; set; } = "";
    public bool Active { get; set; } = true;
    public int SortOrder { get; set; }
}
