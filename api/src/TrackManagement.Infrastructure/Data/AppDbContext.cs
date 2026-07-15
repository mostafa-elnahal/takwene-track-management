using Microsoft.EntityFrameworkCore;
using TrackManagement.Domain;

namespace TrackManagement.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Dsp> Dsps => Set<Dsp>();
    public DbSet<TrackDistribution> TrackDistributions => Set<TrackDistribution>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Artist>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Name).IsRequired().HasMaxLength(200);
            e.Property(a => a.Email).IsRequired().HasMaxLength(200);
            e.Property(a => a.Country).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Track>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Title).IsRequired().HasMaxLength(300);
            e.Property(t => t.Isrc).IsRequired().HasMaxLength(20);
            e.HasIndex(t => t.Isrc).IsUnique();
            e.Property(t => t.Genre).IsRequired().HasMaxLength(100);
            e.Property(t => t.Status)
                .HasConversion<string>()
                .HasMaxLength(20);
            e.HasOne(t => t.Artist)
                .WithMany(a => a.Tracks)
                .HasForeignKey(t => t.ArtistId);
        });

        modelBuilder.Entity<Dsp>(e =>
        {
            e.HasKey(d => d.Id);
            e.Property(d => d.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<TrackDistribution>(e =>
        {
            e.HasKey(td => td.Id);
            e.Property(td => td.Status)
                .HasConversion<string>()
                .HasMaxLength(20);
            e.HasOne(td => td.Track)
                .WithMany(t => t.Distributions)
                .HasForeignKey(td => td.TrackId);
            e.HasOne(td => td.Dsp)
                .WithMany(d => d.TrackDistributions)
                .HasForeignKey(td => td.DspId);
        });
    }
}
