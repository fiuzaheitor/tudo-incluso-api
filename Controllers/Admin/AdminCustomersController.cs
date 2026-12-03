using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.DTOs.Queries;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers.Admin;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/customers")]
public class AdminCustomersController(CustomerService customers) : ControllerBase
{
    [HttpGet]
    public Task<PagedResponse<CustomerResponse>> List([FromQuery] CustomerFilter filter) => customers.ListAsync(filter);
}
