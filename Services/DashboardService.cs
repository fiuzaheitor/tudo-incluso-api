using Microsoft.EntityFrameworkCore;
using TudoInclusoApi.Data;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Mappings;
using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Services;

public class DashboardService(AppDbContext db)
{
    public async Task<DashboardResponse> GetAsync()
    {
        var validOrders = db.Orders.Where(o => o.Status != OrderStatus.Canceled);
        var revenue = await validOrders.SumAsync(o => o.Total);
        var validCount = await validOrders.CountAsync();

        return new DashboardResponse(
            revenue,
            await db.Orders.CountAsync(),
            await db.Users.CountAsync(u => u.Role == Role.Customer),
            await db.Items.CountAsync(),
            validCount == 0 ? 0 : Math.Round(revenue / validCount, 2),
            await RevenueByDayAsync(),
            await OrdersByStatusAsync(),
            await RevenueByTypeAsync(),
            await TopItemsAsync(),
            await RecentOrdersAsync());
    }

    private async Task<List<DailyRevenue>> RevenueByDayAsync()
    {
        var since = DateTime.UtcNow.Date.AddDays(-13);
        var orders = await db.Orders
            .Where(o => o.Status != OrderStatus.Canceled && o.CreatedAt >= since)
            .Select(o => new { o.CreatedAt, o.Total })
            .ToListAsync();

        return Enumerable.Range(0, 14)
            .Select(offset => since.AddDays(offset))
            .Select(day => new DailyRevenue(day.ToString("yyyy-MM-dd"), orders.Where(o => o.CreatedAt.Date == day).Sum(o => o.Total)))
            .ToList();
    }

    private async Task<List<StatusCount>> OrdersByStatusAsync()
    {
        var counts = await db.Orders.GroupBy(o => o.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync();
        return Enum.GetValues<OrderStatus>()
            .Select(status => new StatusCount(status, counts.FirstOrDefault(c => c.Key == status)?.Count ?? 0))
            .ToList();
    }

    private async Task<List<TypeRevenue>> RevenueByTypeAsync()
    {
        var totals = await db.OrderItems
            .Where(oi => oi.Order.Status != OrderStatus.Canceled)
            .GroupBy(oi => oi.Type)
            .Select(g => new { g.Key, Total = g.Sum(x => x.Total) })
            .ToListAsync();
        return Enum.GetValues<ItemType>()
            .Select(type => new TypeRevenue(type, totals.FirstOrDefault(t => t.Key == type)?.Total ?? 0))
            .ToList();
    }

    private async Task<List<TopItem>> TopItemsAsync()
    {
        var items = await db.OrderItems
            .Where(oi => oi.Order.Status != OrderStatus.Canceled)
            .GroupBy(oi => new { oi.ItemId, oi.Name })
            .Select(g => new { g.Key.ItemId, g.Key.Name, Quantity = g.Sum(x => x.Quantity), Revenue = g.Sum(x => x.Total) })
            .OrderByDescending(x => x.Revenue)
            .Take(5)
            .ToListAsync();
        return items.Select(x => new TopItem(x.ItemId, x.Name, x.Quantity, x.Revenue)).ToList();
    }

    private async Task<List<OrderResponse>> RecentOrdersAsync()
    {
        var orders = await db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.User)
            .OrderByDescending(o => o.CreatedAt)
            .Take(6)
            .ToListAsync();
        return orders.Select(o => o.ToResponse(includeCustomer: true)).ToList();
    }
}
