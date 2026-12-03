using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.Common;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController(OrderService orders) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request)
    {
        var order = await orders.CreateAsync(User.GetUserId(), request);
        return Created($"/api/orders/{order.Id}", order);
    }

    [HttpGet("me")]
    public Task<List<OrderResponse>> Mine() => orders.ListByUserAsync(User.GetUserId());
}
