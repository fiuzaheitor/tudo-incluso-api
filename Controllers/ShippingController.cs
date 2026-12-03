using Microsoft.AspNetCore.Mvc;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Controllers;

[ApiController]
[Route("api/shipping")]
public class ShippingController(OrderService orders) : ControllerBase
{
    [HttpPost("quote")]
    public Task<ShippingQuoteResponse> Quote(ShippingQuoteRequest request) => orders.QuoteShippingAsync(request);
}
