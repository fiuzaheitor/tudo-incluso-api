using TudoInclusoApi.Models;
using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Services;

public static class PriceCalculator
{
    public const decimal FreeShippingFrom = 499m;
    private static readonly int[] RegionDistance = [0, 1, 2, 2, 4, 5, 6, 4, 2, 3];

    public static decimal LineTotal(ItemType type, decimal unitPrice, int quantity, int? rentalDays) =>
        unitPrice * quantity * (type == ItemType.Rental ? rentalDays ?? 1 : 1);

    public static bool NeedsShipping(IEnumerable<ItemType> types) => types.Any(t => t != ItemType.Service);

    public static List<ShippingOption> ShippingOptions(string zipCode, decimal subtotal)
    {
        var distance = RegionDistance[zipCode[0] - '0'];
        var fee = 15.90m + distance * 4m;
        return
        [
            new(ShippingMethod.Standard, "Econômico", subtotal >= FreeShippingFrom ? 0 : fee, 3 + distance),
            new(ShippingMethod.Express, "Expresso", fee * 2 + 10m, 1 + distance / 2)
        ];
    }
}
