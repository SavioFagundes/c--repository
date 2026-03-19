using Microsoft.EntityFrameworkCore;
using StockManagementSystem.Application.DTOs;

namespace StockManagementSystem.Application.Extensions;

public static class QueryExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(this IQueryable<T> query, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var sanitizedPage = pageNumber <= 0 ? 1 : pageNumber;
        var sanitizedSize = pageSize <= 0 ? 10 : pageSize;
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip((sanitizedPage - 1) * sanitizedSize)
            .Take(sanitizedSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<T>
        {
            Items = items,
            PageNumber = sanitizedPage,
            PageSize = sanitizedSize,
            TotalCount = totalCount
        };
    }
}
