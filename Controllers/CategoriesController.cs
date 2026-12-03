using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(CategoryService categories) : ControllerBase
{
    [HttpGet]
    public Task<List<CategoryResponse>> List(string? type) => categories.ListAsync(type);
}
