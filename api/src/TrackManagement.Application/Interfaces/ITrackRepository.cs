using TrackManagement.Domain;

namespace TrackManagement.Application.Interfaces;

public interface ITrackRepository
{
    Task<Track> CreateAsync(Track track, CancellationToken cancellationToken = default);
    Task<List<Track>> GetAllAsync(int? artistId = null, string? genre = null, TrackStatus? status = null, CancellationToken cancellationToken = default);
    Task<Track?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Track track, CancellationToken cancellationToken = default);
}
