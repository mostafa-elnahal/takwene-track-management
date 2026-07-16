using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrackManagement.Domain;

namespace TrackManagement.Infrastructure.Data.Configurations;

public class TrackDistributionConfiguration : IEntityTypeConfiguration<TrackDistribution>
{
    public void Configure(EntityTypeBuilder<TrackDistribution> builder)
    {
        builder.HasKey(td => td.Id);
        builder.Property(td => td.Status)
            .HasConversion<string>()
            .HasMaxLength(20);
        builder.HasOne(td => td.Track)
            .WithMany(t => t.Distributions)
            .HasForeignKey(td => td.TrackId);
        builder.HasOne(td => td.Dsp)
            .WithMany(d => d.TrackDistributions)
            .HasForeignKey(td => td.DspId);
    }
}
