using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Persistance.Configurations;

internal sealed class MediaRequestConfiguration : IEntityTypeConfiguration<MediaRequest>
{
    private const string ServiceId = "ServiceId";

    public void Configure(EntityTypeBuilder<MediaRequest> builder)
    {
        builder.HasOne(x => x.Service)
            .WithMany()
            .HasForeignKey(ServiceId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasKey(nameof(MediaRequest.TmdbId), nameof(MediaRequest.Type), ServiceId);
        builder.Property(x => x.TmdbId).ValueGeneratedNever();
    }
}
