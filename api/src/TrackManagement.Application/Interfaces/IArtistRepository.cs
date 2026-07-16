using TrackManagement.Domain;

namespace TrackManagement.Application.Interfaces;

public interface IArtistRepository
{
    Task<Artist> CreateAsync(Artist artist, CancellationToken cancellationToken = default);
    Task<List<Artist>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Artist?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
