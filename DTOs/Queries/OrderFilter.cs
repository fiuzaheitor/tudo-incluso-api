namespace TudoInclusoApi.DTOs.Queries;

public class OrderFilter : PageQuery
{
    public string? Status { get; set; }
    public string? Q { get; set; }
}
