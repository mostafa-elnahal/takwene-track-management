using FluentValidation;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Exceptions;
using TrackManagement.Application.Interfaces;
using TrackManagement.Domain;

namespace TrackManagement.Application.Services;

public class ArtistService(
    IValidator<CreateArtistRequest> validator,
    IArtistRepository repository) : IArtistService
{
    public async Task<ArtistResponse> CreateAsync(CreateArtistRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var artist = new Artist
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Country = request.Country.Trim()
        };

        var created = await repository.CreateAsync(artist, cancellationToken);

        return new ArtistResponse
        {
            Id = created.Id,
            Name = created.Name,
            Email = created.Email,
            Country = created.Country
        };
    }

    public async Task<List<ArtistResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var artists = await repository.GetAllAsync(cancellationToken);
        return artists.Select(a => new ArtistResponse
        {
            Id = a.Id,
            Name = a.Name,
            Email = a.Email,
            Country = a.Country
        }).ToList();
    }
}
