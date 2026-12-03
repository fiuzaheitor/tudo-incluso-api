using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.DTOs.Queries;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers.Admin;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/orders")]
public class AdminOrdersController(OrderService orders) : ControllerBase
{
    [HttpGet]
    public Task<PagedResponse<OrderResponse>> List([FromQuery] OrderFilter filter) => orders.AdminListAsync(filter);

    [HttpGet("{id:int}")]
    public Task<OrderResponse> Get(int id) => orders.AdminGetAsync(id);

    [HttpPatch("{id:int}/status")]
    public Task<OrderResponse> UpdateStatus(int id, OrderStatusRequest request) => orders.UpdateStatusAsync(id, request.Status);
}
