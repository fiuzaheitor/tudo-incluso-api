using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.Common;
using TudoInclusoApi.DTOs.Queries;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers;

[ApiController]
[Route("api/items")]
public class ItemsController(ItemService items, ReviewService reviews) : ControllerBase
{
    [HttpGet]
    public Task<PagedResponse<ItemSummaryResponse>> List([FromQuery] ItemFilter filter) => items.ListAsync(filter);

    [HttpGet("{slug}")]
    public Task<ItemDetailResponse> Get(string slug) => items.GetBySlugAsync(slug);

    [Authorize]
    [HttpPost("{id:int}/reviews")]
    public async Task<ActionResult<ReviewResponse>> Review(int id, ReviewRequest request) =>
        Created($"/api/items/{id}/reviews", await reviews.SaveAsync(id, User.GetUserId(), request));
}
