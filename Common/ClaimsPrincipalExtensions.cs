using System.Security.Claims;

namespace TudoInclusoApi.Common;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user) => int.Parse(user.FindFirstValue("sub")!);
}
