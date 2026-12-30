using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Viewarr.Modules.Discover.Persistance.Models;

namespace Viewarr.Modules.Discover.Persistance.Configurations;

internal sealed class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Services");
        builder.HasKey(x => x.Id);

        builder.HasDiscriminator<string>("Service")
            .HasValue<SonarrService>("Sonarr")
            .HasValue<JellyfinService>("Jellyfin");

        builder.HasIndex("Service", nameof(Service.Name)).IsUnique();
    }
}
