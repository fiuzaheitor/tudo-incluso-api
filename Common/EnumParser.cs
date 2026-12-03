namespace TudoInclusoApi.Common;

public static class EnumParser
{
    public static T? Parse<T>(string? value) where T : struct, Enum =>
        Enum.TryParse<T>(value, true, out var result) && Enum.IsDefined(result) ? result : null;
}
