using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.DTOs.Queries;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers.Admin;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/reviews")]
public class AdminReviewsController(ReviewService reviews) : ControllerBase
{
    [HttpGet]
    public Task<PagedResponse<AdminReviewResponse>> List([FromQuery] PageQuery paging) => reviews.AdminListAsync(paging);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await reviews.DeleteAsync(id);
        return NoContent();
    }
}
