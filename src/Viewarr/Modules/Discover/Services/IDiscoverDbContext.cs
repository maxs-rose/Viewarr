using Microsoft.EntityFrameworkCore;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Services;

public interface IDiscoverDbContext
{
    DbSet<Watchlist> Watchlists { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}