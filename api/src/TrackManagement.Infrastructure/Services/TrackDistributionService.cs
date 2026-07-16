using Microsoft.EntityFrameworkCore;
using TrackManagement.Application.Interfaces;
using TrackManagement.Domain;
using TrackManagement.Infrastructure.Data;

namespace TrackManagement.Infrastructure.Services;

public class TrackDistributionService : ITrackDistributionService
{
    private readonly AppDbContext _db;

    public TrackDistributionService(AppDbContext db) => _db = db;

    public async Task<List<TrackDistribution>> DistributeToDspAsync(int trackId, List<int> dspIds, CancellationToken cancellationToken = default)
    {
        var track = await _db.Tracks.FindAsync([trackId], cancellationToken)
            ?? throw new KeyNotFoundException($"Track with id {trackId} not found.");

        var distributions = new List<TrackDistribution>();

        foreach (var dspId in dspIds)
        {
            var dsp = await _db.Dsps.FindAsync([dspId], cancellationToken)
                ?? throw new KeyNotFoundException($"DSP with id {dspId} not found.");

            var distribution = new TrackDistribution
            {
                TrackId = trackId,
                DspId = dspId,
                SubmittedAt = DateTime.UtcNow,
                Status = DistributionStatus.Pending
            };

            _db.TrackDistributions.Add(distribution);
            distributions.Add(distribution);
        }

        track.Status = TrackStatus.Submitted;
        await _db.SaveChangesAsync(cancellationToken);

        return distributions;
    }
}
