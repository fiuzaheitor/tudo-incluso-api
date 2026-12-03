using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TudoInclusoApi.Common;

public static partial class SlugGenerator
{
    public static string Create(string text)
    {
        var builder = new StringBuilder();
        foreach (var character in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark) continue;
            builder.Append(char.IsLetterOrDigit(character) ? char.ToLowerInvariant(character) : '-');
        }

        var slug = RepeatedDashes().Replace(builder.ToString(), "-").Trim('-');
        return slug.Length == 0 ? "item" : slug;
    }

    [GeneratedRegex("-+")]
    private static partial Regex RepeatedDashes();
}
