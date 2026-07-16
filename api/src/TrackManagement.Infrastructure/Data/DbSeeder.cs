using Microsoft.EntityFrameworkCore;
using TrackManagement.Domain;

namespace TrackManagement.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Dsps.AnyAsync())
            return;

        var dsps = new[]
        {
            new Dsp { Id = 1, Name = "Spotify" },
            new Dsp { Id = 2, Name = "Apple Music" },
            new Dsp { Id = 3, Name = "YouTube" }
        };

        var artists = new[]
        {
            new Artist { Id = 1, Name = "Amina Cole", Email = "amina.cole@example.com", Country = "United States" },
            new Artist { Id = 2, Name = "James Okafor", Email = "james.okafor@example.com", Country = "Nigeria" },
            new Artist { Id = 3, Name = "Luna Reyes", Email = "luna.reyes@example.com", Country = "Brazil" },
            new Artist { Id = 4, Name = "The Northern Lights", Email = "booking@northernlights.co.uk", Country = "United Kingdom" }
        };

        var tracks = new[]
        {
            new Track { Id = 1, Title = "Midnight Echo", ArtistId = 1, Isrc = "USRC17607839", ReleaseDate = new DateOnly(2025, 3, 14), Genre = "Pop", Status = TrackStatus.Draft },
            new Track { Id = 2, Title = "City Lights", ArtistId = 1, Isrc = "USRC17607840", ReleaseDate = new DateOnly(2025, 5, 2), Genre = "Pop", Status = TrackStatus.Submitted },
            new Track { Id = 3, Title = "Lagoon Dreams", ArtistId = 2, Isrc = "NGRC17607841", ReleaseDate = new DateOnly(2024, 11, 20), Genre = "Afrobeats", Status = TrackStatus.Distributed },
            new Track { Id = 4, Title = "Rhythm of Lagos", ArtistId = 2, Isrc = "NGRC17607842", ReleaseDate = new DateOnly(2025, 1, 8), Genre = "Afrobeats", Status = TrackStatus.Submitted },
            new Track { Id = 5, Title = "Samba Sunrise", ArtistId = 3, Isrc = "BRRC17607843", ReleaseDate = new DateOnly(2025, 2, 18), Genre = "Electronic", Status = TrackStatus.Draft },
            new Track { Id = 6, Title = "Rio Pulse", ArtistId = 3, Isrc = "BRRC17607844", ReleaseDate = new DateOnly(2024, 9, 30), Genre = "Electronic", Status = TrackStatus.Distributed },
            new Track { Id = 7, Title = "Highland Storm", ArtistId = 4, Isrc = "GBRC17607845", ReleaseDate = new DateOnly(2025, 4, 11), Genre = "Rock", Status = TrackStatus.Draft },
            new Track { Id = 8, Title = "Neon Skies", ArtistId = 4, Isrc = "GBRC17607846", ReleaseDate = new DateOnly(2024, 12, 5), Genre = "Rock", Status = TrackStatus.Submitted },
            new Track { Id = 9, Title = "Golden Hour", ArtistId = 1, Isrc = "USRC17607847", ReleaseDate = new DateOnly(2025, 6, 1), Genre = "Hip-Hop", Status = TrackStatus.Submitted },
            new Track { Id = 10, Title = "Velvet Night", ArtistId = 2, Isrc = "NGRC17607848", ReleaseDate = new DateOnly(2025, 7, 19), Genre = "Hip-Hop", Status = TrackStatus.Distributed }
        };

        var distributions = new[]
        {
            new TrackDistribution { Id = 1, TrackId = 2, DspId = 1, SubmittedAt = new DateTime(2025, 5, 3, 10, 0, 0, DateTimeKind.Utc), Status = DistributionStatus.Pending },
            new TrackDistribution { Id = 2, TrackId = 2, DspId = 2, SubmittedAt = new DateTime(2025, 5, 3, 10, 0, 0, DateTimeKind.Utc), Status = DistributionStatus.Pending },
            new TrackDistribution { Id = 3, TrackId = 3, DspId = 1, SubmittedAt = new DateTime(2024, 11, 25, 14, 30, 0, DateTimeKind.Utc), Status = DistributionStatus.Live },
            new TrackDistribution { Id = 4, TrackId = 3, DspId = 2, SubmittedAt = new DateTime(2024, 11, 25, 14, 30, 0, DateTimeKind.Utc), Status = DistributionStatus.Live },
            new TrackDistribution { Id = 5, TrackId = 3, DspId = 3, SubmittedAt = new DateTime(2024, 11, 26, 9, 15, 0, DateTimeKind.Utc), Status = DistributionStatus.Rejected },
            new TrackDistribution { Id = 6, TrackId = 6, DspId = 1, SubmittedAt = new DateTime(2024, 10, 1, 8, 0, 0, DateTimeKind.Utc), Status = DistributionStatus.Live },
            new TrackDistribution { Id = 7, TrackId = 8, DspId = 3, SubmittedAt = new DateTime(2024, 12, 6, 16, 45, 0, DateTimeKind.Utc), Status = DistributionStatus.Pending },
            new TrackDistribution { Id = 8, TrackId = 10, DspId = 2, SubmittedAt = new DateTime(2025, 7, 20, 11, 20, 0, DateTimeKind.Utc), Status = DistributionStatus.Live }
        };

        context.Dsps.AddRange(dsps);
        context.Artists.AddRange(artists);
        context.Tracks.AddRange(tracks);
        context.TrackDistributions.AddRange(distributions);

        await context.SaveChangesAsync();
    }
}
