using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.Common;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers;

[ApiController]
[Authorize]
[Route("api/me")]
public class AccountController(AuthService auth) : ControllerBase
{
    [HttpGet]
    public Task<UserResponse> Get() => auth.GetProfileAsync(User.GetUserId());

    [HttpPut]
    public Task<UserResponse> Update(UpdateProfileRequest request) => auth.UpdateProfileAsync(User.GetUserId(), request);
}
