using Microsoft.EntityFrameworkCore;
using TudoInclusoApi.DTOs.Queries;
using TudoInclusoApi.DTOs.Responses;

namespace TudoInclusoApi.Common;

public static class QueryableExtensions
{
    public static async Task<PagedResponse<TResult>> ToPagedAsync<TSource, TResult>(
        this IQueryable<TSource> query, PageQuery paging, Func<TSource, TResult> map)
    {
        var page = Math.Max(paging.Page ?? 1, 1);
        var pageSize = Math.Clamp(paging.PageSize ?? 12, 1, 100);
        var total = await query.CountAsync();
        var rows = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResponse<TResult>(rows.Select(map).ToList(), total, page, pageSize);
    }
}
