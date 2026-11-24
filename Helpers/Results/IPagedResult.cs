using Microsoft.EntityFrameworkCore;

namespace ElearningMvc.Helpers.Results;

/// <summary>Page metadata, independent of the item type, so one pager partial fits every list.</summary>
public interface IPagedResult
{
    int Page { get; }
    int TotalPages { get; }
    int TotalCount { get; }
}
