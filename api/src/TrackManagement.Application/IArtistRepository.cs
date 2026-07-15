using TrackManagement.Domain;

namespace TrackManagement.Application;

public interface IArtistRepository
{
    Task<Artist> CreateAsync(Artist artist);
    Task<List<Artist>> GetAllAsync();
    Task<Artist?> GetByIdAsync(int id);
}
