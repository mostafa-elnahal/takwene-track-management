using Microsoft.EntityFrameworkCore;
using TrackManagement.Application.Interfaces;
using TrackManagement.Domain;

namespace TrackManagement.Infrastructure.Data;

public class ArtistRepository : IArtistRepository
{
    private readonly AppDbContext _db;

    public ArtistRepository(AppDbContext db) => _db = db;

    public async Task<Artist> CreateAsync(Artist artist, CancellationToken cancellationToken = default)
    {
        _db.Artists.Add(artist);
        await _db.SaveChangesAsync(cancellationToken);
        return artist;
    }

    public async Task<List<Artist>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _db.Artists.OrderBy(a => a.Name).ToListAsync(cancellationToken);

    public async Task<Artist?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _db.Artists.FindAsync([id], cancellationToken);
}
