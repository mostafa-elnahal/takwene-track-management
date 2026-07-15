using TrackManagement.Domain;

namespace TrackManagement.Application.Interfaces;

public interface IArtistRepository
{
    Task<Artist> CreateAsync(Artist artist);
    Task<List<Artist>> GetAllAsync();
    Task<Artist?> GetByIdAsync(int id);
}
