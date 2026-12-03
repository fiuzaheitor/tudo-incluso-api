namespace TudoInclusoApi.DTOs.Queries;

public class ItemFilter : PageQuery
{
    public string? Type { get; set; }
    public string? Category { get; set; }
    public string? Q { get; set; }
    public bool? Offer { get; set; }
    public bool? Featured { get; set; }
    public string? Sort { get; set; }
}
