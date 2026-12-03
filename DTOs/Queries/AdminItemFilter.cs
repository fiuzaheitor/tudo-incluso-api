namespace TudoInclusoApi.DTOs.Queries;

public class AdminItemFilter : PageQuery
{
    public string? Type { get; set; }
    public string? Q { get; set; }
}
