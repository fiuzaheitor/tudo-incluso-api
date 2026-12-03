using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers;

[ApiController]
[Route("api/banners")]
public class BannersController(BannerService banners) : ControllerBase
{
    [HttpGet]
    public Task<List<BannerResponse>> List() => banners.ListActiveAsync();
}
