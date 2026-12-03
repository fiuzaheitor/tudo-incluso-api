using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request) =>
        Created("/api/me", await auth.RegisterAsync(request));

    [HttpPost("login")]
    public Task<AuthResponse> Login(LoginRequest request) => auth.LoginAsync(request);

    [HttpPost("forgot-password")]
    public MessageResponse ForgotPassword(ForgotPasswordRequest request) => auth.ForgotPassword(request);
}
