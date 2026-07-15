using Microsoft.EntityFrameworkCore;
using TrackManagement.Application.Interfaces;
using TrackManagement.Domain;

namespace TrackManagement.Infrastructure.Data;

public class TrackRepository : ITrackRepository
{
    private readonly AppDbContext _db;

    public TrackRepository(AppDbContext db) => _db = db;

    public async Task<Track> CreateAsync(Track track)
    {
        _db.Tracks.Add(track);
        await _db.SaveChangesAsync();
        return track;
    }

    public async Task<List<Track>> GetAllAsync(int? artistId = null, string? genre = null, TrackStatus? status = null)
    {
        var query = _db.Tracks
            .Include(t => t.Artist)
            .AsQueryable();

        if (artistId.HasValue)
            query = query.Where(t => t.ArtistId == artistId.Value);
        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(t => t.Genre == genre);
        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        return await query.OrderBy(t => t.Title).ToListAsync();
    }

    public async Task<Track?> GetByIdAsync(int id) =>
        await _db.Tracks
            .Include(t => t.Artist)
            .Include(t => t.Distributions)
                .ThenInclude(d => d.Dsp)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task UpdateAsync(Track track)
    {
        _db.Tracks.Update(track);
        await _db.SaveChangesAsync();
    }
}
