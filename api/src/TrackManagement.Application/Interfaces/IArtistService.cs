using TrackManagement.Application.DTOs;

namespace TrackManagement.Application.Interfaces;

public interface IArtistService
{
    Task<ArtistResponse> CreateAsync(CreateArtistRequest request, CancellationToken cancellationToken = default);
    Task<List<ArtistResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
