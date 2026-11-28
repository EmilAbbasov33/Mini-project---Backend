using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Helpers.Extensions;

public static class PagingExtensions
{
    public const int DefaultPageSize = 12;

    /// <summary>
    /// Runs a COUNT and a single page query. The source must already be ordered by a unique key,
    /// otherwise rows can repeat or go missing between pages.
    /// </summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> orderedQuery, int page, int pageSize = DefaultPageSize, CancellationToken ct = default)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        var totalCount = await orderedQuery.CountAsync(ct);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var items = await orderedQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<T>(items, page, pageSize, totalCount);
    }
}
