namespace TudoInclusoApi.Common;

public static class StringExtensions
{
    public static string OnlyDigits(this string? value) => new((value ?? "").Where(char.IsDigit).ToArray());

    public static string? TrimToNull(this string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static string ToLikePattern(this string term) =>
        $"%{term.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public static bool IsValidImageUrl(this string? url) =>
        !string.IsNullOrWhiteSpace(url) &&
        (url.StartsWith('/') || (Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http"));
}
