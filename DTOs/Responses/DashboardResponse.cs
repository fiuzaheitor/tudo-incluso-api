using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.DTOs.Responses;

public record DashboardResponse(
    decimal Revenue,
    int OrdersCount,
    int CustomersCount,
    int ItemsCount,
    decimal AverageTicket,
    List<DailyRevenue> RevenueByDay,
    List<StatusCount> OrdersByStatus,
    List<TypeRevenue> RevenueByType,
    List<TopItem> TopItems,
    List<OrderResponse> RecentOrders);

public record DailyRevenue(string Date, decimal Total);

public record StatusCount(OrderStatus Status, int Count);

public record TypeRevenue(ItemType Type, decimal Total);

public record TopItem(int? ItemId, string Name, int Quantity, decimal Revenue);
