using TudoInclusoApi.Models;

namespace TudoInclusoApi.DTOs.Responses;

public record ShippingQuoteResponse(bool Required, decimal Subtotal, List<ShippingOption> Options);
