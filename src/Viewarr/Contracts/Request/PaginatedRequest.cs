using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using FastEndpoints;

namespace Viewarr.Contracts.Request;

public record PaginatedRequest : IPagination
{
    [QueryParam]
    [BindFrom("page")]
    [DefaultValue(1)]
    [Range(1, int.MaxValue, ErrorMessage = "Page must be at least 1")]
    public int Page { get; init; } = 1;

    [QueryParam]
    [BindFrom("limit")]
    [DefaultValue(10)]
    [Range(1, 100, ErrorMessage = "Limit must be between 1 and 100")]
    public int Limit { get; init; } = 10;
}

public interface IPagination
{
    public int Limit { get; }

    public int Page { get; }
}