using TrackManagement.Domain;

namespace TrackManagement.Application;

public interface ITrackDistributionService
{
    Task<List<TrackDistribution>> DistributeToDspAsync(int trackId, List<int> dspIds);
}
