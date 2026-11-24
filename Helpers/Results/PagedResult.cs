using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Helpers.Results;

/// <summary>One page of a larger, ordered result set.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount) : IPagedResult
{
    public int TotalPages => TotalCount == 0 ? 1 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
