using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.DTOs.Queries;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers.Admin;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/items")]
public class AdminItemsController(ItemService items) : ControllerBase
{
    [HttpGet]
    public Task<PagedResponse<AdminItemResponse>> List([FromQuery] AdminItemFilter filter) => items.AdminListAsync(filter);

    [HttpGet("{id:int}")]
    public Task<AdminItemResponse> Get(int id) => items.AdminGetAsync(id);

    [HttpPost]
    public async Task<ActionResult<AdminItemResponse>> Create(ItemRequest request)
    {
        var item = await items.CreateAsync(request);
        return Created($"/api/admin/items/{item.Id}", item);
    }

    [HttpPut("{id:int}")]
    public Task<AdminItemResponse> Update(int id, ItemRequest request) => items.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await items.DeleteAsync(id);
        return NoContent();
    }
}
