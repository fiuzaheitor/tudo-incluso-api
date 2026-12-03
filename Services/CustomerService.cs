using Microsoft.EntityFrameworkCore;
using TudoInclusoApi.Common;
using TudoInclusoApi.Data;
using TudoInclusoApi.DTOs.Queries;
using TudoInclusoApi.DTOs.Responses;
using TudoInclusoApi.Models.Enums;

namespace TudoInclusoApi.Services;

public class CustomerService(AppDbContext db)
{
    public async Task<PagedResponse<CustomerResponse>> ListAsync(CustomerFilter filter)
    {
        var query = db.Users.AsNoTracking().Where(u => u.Role == Role.Customer);
        if (!string.IsNullOrWhiteSpace(filter.Q))
        {
            var like = filter.Q.ToLikePattern();
            query = query.Where(u => EF.Functions.ILike(u.Name, like) || EF.Functions.ILike(u.Email, like));
        }

        return await query
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new CustomerResponse(
                u.Id, u.Name, u.Email, u.Phone, u.Role, u.CreatedAt,
                u.Orders.Count,
                u.Orders.Where(o => o.Status != OrderStatus.Canceled).Sum(o => o.Total)))
            .ToPagedAsync(filter, customer => customer);
    }
}
