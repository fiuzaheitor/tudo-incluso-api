using Microsoft.EntityFrameworkCore;
using TudoInclusoApi.Common;
using TudoInclusoApi.Data;
using TudoInclusoApi.DTOs.Queries;
using TudoInclusoApi.DTOs.Requests;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Mappings;
using TudoInclusoApi.Models;
using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Services;

public class OrderService(AppDbContext db)
{
    private record PricedLine(Item Item, int Quantity, int? RentalDays, decimal Total);

    public async Task<ShippingQuoteResponse> QuoteShippingAsync(ShippingQuoteRequest request)
    {
        var zipCode = ValidZipCode(request.ZipCode);
        var lines = await PriceCartAsync(request.Items);
        var subtotal = lines.Sum(l => l.Total);
        var required = PriceCalculator.NeedsShipping(lines.Select(l => l.Item.Type));
        return new ShippingQuoteResponse(required, subtotal, required ? PriceCalculator.ShippingOptions(zipCode, subtotal) : []);
    }

    public async Task<OrderResponse> CreateAsync(int userId, CreateOrderRequest request)
    {
        var zipCode = ValidZipCode(request.ZipCode);
        var address = request.Address.TrimToNull() ?? throw ApiException.BadRequest("Informe o endereço.");
        var paymentMethod = request.PaymentMethod ?? throw ApiException.BadRequest("Escolha a forma de pagamento.");
        var lines = await PriceCartAsync(request.Items);
        var subtotal = lines.Sum(l => l.Total);
        var shipping = ChooseShipping(lines, zipCode, subtotal, request.ShippingMethod);

        var order = new Order
        {
            UserId = userId,
            Status = OrderStatus.Received,
            PaymentMethod = paymentMethod,
            ShippingMethod = shipping?.Method,
            Subtotal = subtotal,
            Shipping = shipping?.Price ?? 0,
            Total = subtotal + (shipping?.Price ?? 0),
            ZipCode = zipCode,
            Address = address,
            Items = lines.Select(ToOrderItem).ToList()
        };
        foreach (var line in lines.Where(l => l.Item.Type == ItemType.Product)) line.Item.Stock -= line.Quantity;

        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order.ToResponse();
    }

    public async Task<List<OrderResponse>> ListByUserAsync(int userId)
    {
        var orders = await db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
        return orders.Select(o => o.ToResponse()).ToList();
    }

    public async Task<PagedResponse<OrderResponse>> AdminListAsync(OrderFilter filter)
    {
        var query = db.Orders.AsNoTracking().Include(o => o.Items).Include(o => o.User).AsSplitQuery();
        if (EnumParser.Parse<OrderStatus>(filter.Status) is { } status) query = query.Where(o => o.Status == status);
        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var like = filter.Q.ToLikePattern();
            var id = int.TryParse(filter.Q.OnlyDigits(), out var number) ? number : -1;
            query = query.Where(o => o.Id == id || EF.Functions.ILike(o.User.Name, like) || EF.Functions.ILike(o.User.Email, like));
        }

        return await query.OrderByDescending(o => o.CreatedAt).ToPagedAsync(filter, o => o.ToResponse(includeCustomer: true));
    }

    public async Task<OrderResponse> AdminGetAsync(int id)
    {
        var order = await db.Orders.AsNoTracking().Include(o => o.Items).Include(o => o.User).FirstOrDefaultAsync(o => o.Id == id)
            ?? throw ApiException.NotFound("Pedido não encontrado.");
        return order.ToResponse(includeCustomer: true);
    }

    public async Task<OrderResponse> UpdateStatusAsync(int id, OrderStatus status)
    {
        var order = await db.Orders
            .Include(o => o.Items).ThenInclude(i => i.Item)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id)
            ?? throw ApiException.NotFound("Pedido não encontrado.");

        if (order.Status == OrderStatus.Canceled && status != OrderStatus.Canceled)
            throw ApiException.BadRequest("Um pedido cancelado não pode ser reaberto.");
        if (order.Status != OrderStatus.Canceled && status == OrderStatus.Canceled)
            foreach (var line in order.Items.Where(i => i.Item is { Type: ItemType.Product })) line.Item!.Stock += line.Quantity;

        order.Status = status;
        await db.SaveChangesAsync();
        return order.ToResponse(includeCustomer: true);
    }

    private static string ValidZipCode(string? value)
    {
        var zipCode = value.OnlyDigits();
        return zipCode.Length == 8 ? zipCode : throw ApiException.BadRequest("Informe um CEP válido com 8 dígitos.");
    }

    private static ShippingOption? ChooseShipping(List<PricedLine> lines, string zipCode, decimal subtotal, ShippingMethod? method)
    {
        if (!PriceCalculator.NeedsShipping(lines.Select(l => l.Item.Type))) return null;
        if (method is null) throw ApiException.BadRequest("Escolha uma opção de frete.");
        return PriceCalculator.ShippingOptions(zipCode, subtotal).First(o => o.Method == method);
    }

    private async Task<List<PricedLine>> PriceCartAsync(List<CartItemRequest>? cart)
    {
        if (cart is null || cart.Count == 0) throw ApiException.BadRequest("O carrinho está vazio.");
        if (cart.Count > 50) throw ApiException.BadRequest("O carrinho pode ter até 50 itens.");

        var ids = cart.Select(l => l.ItemId).Distinct().ToList();
        var items = await db.Items.Where(i => ids.Contains(i.Id)).ToDictionaryAsync(i => i.Id);
        var lines = new List<PricedLine>();
        foreach (var line in cart)
        {
            if (!items.TryGetValue(line.ItemId, out var item) || !item.Active)
                throw ApiException.BadRequest("Um dos itens do carrinho não está mais disponível.");
            if (line.Quantity is < 1 or > 99) throw ApiException.BadRequest($"Quantidade inválida para {item.Name}.");

            int? days = item.Type == ItemType.Rental ? line.RentalDays : null;
            if (item.Type == ItemType.Rental && days is not (>= 1 and <= 90))
                throw ApiException.BadRequest($"A locação de {item.Name} precisa ter de 1 a 90 dias.");

            lines.Add(new PricedLine(item, line.Quantity, days, PriceCalculator.LineTotal(item.Type, item.Price, line.Quantity, days)));
        }

        var shortage = lines.Where(l => l.Item.Type == ItemType.Product).GroupBy(l => l.Item)
            .FirstOrDefault(group => group.Sum(l => l.Quantity) > group.Key.Stock);
        if (shortage is not null)
            throw ApiException.BadRequest($"Estoque insuficiente para {shortage.Key.Name}. Disponível: {shortage.Key.Stock}.");

        return lines;
    }

    private static OrderItem ToOrderItem(PricedLine line) => new()
    {
        ItemId = line.Item.Id,
        Type = line.Item.Type,
        Name = line.Item.Name,
        ImageUrl = line.Item.ImageUrl,
        UnitPrice = line.Item.Price,
        Quantity = line.Quantity,
        RentalDays = line.RentalDays,
        Total = line.Total
    };
}
