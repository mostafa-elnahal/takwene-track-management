using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrackManagement.Domain;

namespace TrackManagement.Infrastructure.Data.Configurations;

public class TrackConfiguration : IEntityTypeConfiguration<Track>
{
    public void Configure(EntityTypeBuilder<Track> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Title).IsRequired().HasMaxLength(300);
        builder.Property(t => t.Isrc).IsRequired().HasMaxLength(20);
        builder.HasIndex(t => t.Isrc).IsUnique();
        builder.Property(t => t.Genre).IsRequired().HasMaxLength(100);
        builder.Property(t => t.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
        builder.HasOne(t => t.Artist)
            .WithMany(a => a.Tracks)
            .HasForeignKey(t => t.ArtistId);
    }
}
