using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TudoInclusoApi.Models;

namespace TudoInclusoApi.Services;

public class TokenService(IConfiguration configuration)
{
    public const string Issuer = "tudo-incluso";

    public static SymmetricSecurityKey SigningKey(IConfiguration configuration) =>
        new(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));

    public string Create(User user) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = Issuer,
        Audience = Issuer,
        Expires = DateTime.UtcNow.AddDays(7),
        SigningCredentials = new SigningCredentials(SigningKey(configuration), SecurityAlgorithms.HmacSha256),
        Claims = new Dictionary<string, object>
        {
            ["sub"] = user.Id.ToString(),
            ["name"] = user.Name,
            ["email"] = user.Email,
            ["role"] = user.Role.ToString().ToLowerInvariant()
        }
    });
}
