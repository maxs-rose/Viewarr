using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Persistance.Configurations;

internal sealed class WatchlistConfiguration : IEntityTypeConfiguration<Watchlist>
{
    public void Configure(EntityTypeBuilder<Watchlist> builder)
    {
        builder.HasKey(x => new { x.TmdbId, x.Type });
        builder.Property(x => x.TmdbId).ValueGeneratedNever();
    }
}