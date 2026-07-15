using TrackManagement.Domain;

namespace TrackManagement.Application;

public interface ITrackRepository
{
    Task<Track> CreateAsync(Track track);
    Task<List<Track>> GetAllAsync(int? artistId = null, string? genre = null, TrackStatus? status = null);
    Task<Track?> GetByIdAsync(int id);
    Task UpdateAsync(Track track);
}
