using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Models;

public record ShippingOption(ShippingMethod Method, string Name, decimal Price, int Days);
