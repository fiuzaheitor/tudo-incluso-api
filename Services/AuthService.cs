using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TudoInclusoApi.Common;
using TudoInclusoApi.Data;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Mappings;
using TudoInclusoApi.Models;
using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Services;

public class AuthService(AppDbContext db, TokenService tokens)
{
    private static readonly PasswordHasher<User> Hasher = new();

    public static string HashPassword(User user, string password) => Hasher.HashPassword(user, password);

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var name = request.Name.TrimToNull() ?? throw ApiException.BadRequest("Informe seu nome.");
        var email = NormalizeEmail(request.Email) ?? throw ApiException.BadRequest("Informe um e-mail válido.");
        if (request.Password is null || request.Password.Length < 6)
            throw ApiException.BadRequest("A senha precisa ter pelo menos 6 caracteres.");
        if (await db.Users.AnyAsync(u => u.Email == email))
            throw ApiException.Conflict("Já existe uma conta com esse e-mail.");

        var user = new User { Name = name, Email = email, Phone = request.Phone.TrimToNull(), Role = Role.Customer };
        user.PasswordHash = HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return new AuthResponse(tokens.Create(user), user.ToResponse());
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email?.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null || request.Password is null ||
            Hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            throw ApiException.Unauthorized("E-mail ou senha inválidos.");

        return new AuthResponse(tokens.Create(user), user.ToResponse());
    }

    public MessageResponse ForgotPassword(ForgotPasswordRequest request)
    {
        var email = request.Email?.Trim();
        if (email is null || !MailAddress.TryCreate(email, out _))
            throw ApiException.BadRequest("Informe um e-mail válido.");

        return new MessageResponse(
            $"Se existir uma conta com {email}, enviaremos as instruções para criar uma nova senha. " +
            "Esta recuperação é simulada e nenhum e-mail é enviado.");
    }

    public async Task<UserResponse> GetProfileAsync(int userId) => (await FindUserAsync(userId)).ToResponse();

    public async Task<UserResponse> UpdateProfileAsync(int userId, UpdateProfileRequest request)
    {
        var user = await FindUserAsync(userId);
        var name = request.Name.TrimToNull() ?? throw ApiException.BadRequest("Informe seu nome.");
        var zipCode = request.ZipCode.OnlyDigits();
        if (zipCode.Length is not (0 or 8)) throw ApiException.BadRequest("Informe um CEP com 8 dígitos.");
        var state = request.State.TrimToNull()?.ToUpperInvariant();
        if (state is not null && state.Length != 2) throw ApiException.BadRequest("Use a sigla do estado com 2 letras.");

        user.Name = name;
        user.Phone = request.Phone.TrimToNull();
        user.ZipCode = zipCode.Length == 0 ? null : zipCode;
        user.Address = request.Address.TrimToNull();
        user.City = request.City.TrimToNull();
        user.State = state;
        await db.SaveChangesAsync();
        return user.ToResponse();
    }

    private async Task<User> FindUserAsync(int userId) =>
        await db.Users.FindAsync(userId) ?? throw ApiException.NotFound("Usuário não encontrado.");

    private static string? NormalizeEmail(string? email)
    {
        var normalized = email?.Trim().ToLowerInvariant();
        return normalized is not null && MailAddress.TryCreate(normalized, out _) ? normalized : null;
    }
}
