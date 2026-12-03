using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers.Admin;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/categories")]
public class AdminCategoriesController(CategoryService categories) : ControllerBase
{
    [HttpGet]
    public Task<List<CategoryResponse>> List() => categories.ListAllAsync();

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(CategoryRequest request)
    {
        var category = await categories.CreateAsync(request);
        return Created($"/api/admin/categories/{category.Id}", category);
    }

    [HttpPut("{id:int}")]
    public Task<CategoryResponse> Update(int id, CategoryRequest request) => categories.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await categories.DeleteAsync(id);
        return NoContent();
    }
}
