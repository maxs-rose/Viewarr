using System.ComponentModel.DataAnnotations;
using Viewarr.Contracts.Request;

namespace Viewarr.Contracts.Response;

public sealed record PaginatedResponse<T>
{
    [Required]
    public required IEnumerable<T> Data { get; init; } = [];

    [Required]
    public required Pagination Pagination { get; init; } = new();

    public static PaginatedResponse<T> Build(IEnumerable<T> data, int page, int pageSize, int totalPages, int total)
    {
        return new PaginatedResponse<T>
        {
            Data = data,
            Pagination = new Pagination
            {
                PageSize = pageSize,
                Page = page,
                LastPage = totalPages,
                Total = total
            }
        };
    }

    public static PaginatedResponse<T> Build((IEnumerable<T> Data, int Total) data, IPagination configuration)
    {
        return new PaginatedResponse<T>
        {
            Data = data.Data,
            Pagination = new Pagination
            {
                PageSize = configuration.Limit,
                Page = configuration.Page,
                LastPage = data.Total == 0 ? 1 : (data.Total + configuration.Limit - 1) / configuration.Limit,
                Total = data.Total
            }
        };
    }
}