using System.ComponentModel.DataAnnotations;

namespace Viewarr.Contracts.Response;

public sealed record Pagination
{
    [Required]
    public int PageSize { get; init; }

    [Required]
    public int Page { get; init; }

    [Required]
    public int LastPage { get; init; }

    [Required]
    public int Total { get; init; }
}