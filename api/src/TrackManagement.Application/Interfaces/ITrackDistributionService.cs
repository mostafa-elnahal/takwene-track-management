using TrackManagement.Domain;

namespace TrackManagement.Application.Interfaces;

public interface ITrackDistributionService
{
    Task<List<TrackDistribution>> DistributeToDspAsync(int trackId, List<int> dspIds, CancellationToken cancellationToken = default);
}
