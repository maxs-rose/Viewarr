using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Persistance.Configurations;

internal sealed class WatchlistConfiguration : IEntityTypeConfiguration<Watchlist>
{
    public void Configure(EntityTypeBuilder<Watchlist> builder)
    {
        // A movie and a TV show can have the same TMDB id, so the type is part of the key.
        builder.HasKey(x => new { x.TmdbId, x.Type });
        builder.Property(x => x.TmdbId).ValueGeneratedNever();
    }
}
