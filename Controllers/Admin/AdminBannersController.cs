using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers.Admin;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/banners")]
public class AdminBannersController(BannerService banners) : ControllerBase
{
    [HttpGet]
    public Task<List<BannerResponse>> List() => banners.ListAllAsync();

    [HttpPost]
    public async Task<ActionResult<BannerResponse>> Create(BannerRequest request)
    {
        var banner = await banners.CreateAsync(request);
        return Created($"/api/admin/banners/{banner.Id}", banner);
    }

    [HttpPut("{id:int}")]
    public Task<BannerResponse> Update(int id, BannerRequest request) => banners.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await banners.DeleteAsync(id);
        return NoContent();
    }
}
