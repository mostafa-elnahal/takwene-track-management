using FluentValidation;
using FluentValidation.Results;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Exceptions;
using TrackManagement.Application.Interfaces;
using TrackManagement.Domain;

namespace TrackManagement.Application.Services;

public class TrackService(
    IValidator<CreateTrackRequest> createValidator,
    IValidator<UpdateStatusRequest> updateStatusValidator,
    IValidator<DistributeRequest> distributeValidator,
    IArtistRepository artistRepository,
    ITrackRepository trackRepository,
    ITrackDistributionService distributionService) : ITrackService
{
    public async Task<TrackDetailResponse> CreateAsync(CreateTrackRequest request, CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var artist = await artistRepository.GetByIdAsync(request.ArtistId, cancellationToken)
            ?? throw new NotFoundException(nameof(Artist), request.ArtistId);

        var track = new Track
        {
            Title = request.Title.Trim(),
            ArtistId = request.ArtistId,
            Isrc = request.Isrc.Trim(),
            ReleaseDate = request.ReleaseDate,
            Genre = request.Genre.Trim()
        };

        var created = await trackRepository.CreateAsync(track, cancellationToken);
        return MapToDetail(created, artist.Name);
    }

    public async Task<List<TrackListItemResponse>> GetAllAsync(
        int? artistId, string? genre, TrackStatus? status, CancellationToken cancellationToken = default)
    {
        var tracks = await trackRepository.GetAllAsync(artistId, genre, status, cancellationToken);
        return tracks.Select(t => new TrackListItemResponse
        {
            Id = t.Id,
            Title = t.Title,
            ArtistName = t.Artist.Name,
            Genre = t.Genre,
            Status = t.Status.ToString()
        }).ToList();
    }

    public async Task<TrackDetailResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var track = await trackRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Track), id);
        return MapToDetail(track);
    }

    public async Task<TrackDetailResponse> UpdateStatusAsync(int id, UpdateStatusRequest request, CancellationToken cancellationToken = default)
    {
        await updateStatusValidator.ValidateAndThrowAsync(request, cancellationToken);

        var track = await trackRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Track), id);

        if (!Enum.TryParse<TrackStatus>(request.Status, ignoreCase: true, out var status))
            throw new FluentValidation.ValidationException(new[]
            {
                new ValidationFailure("Status", $"Status must be one of: {string.Join(", ", Enum.GetNames<TrackStatus>())}.")
            });

        track.Status = status;
        await trackRepository.UpdateAsync(track, cancellationToken);

        return MapToDetail(track);
    }

    public async Task<TrackDetailResponse> DistributeAsync(int id, DistributeRequest request, CancellationToken cancellationToken = default)
    {
        await distributeValidator.ValidateAndThrowAsync(request, cancellationToken);

        var track = await trackRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Track), id);

        try
        {
            await distributionService.DistributeToDspAsync(id, request.DspIds, cancellationToken);
        }
        catch (KeyNotFoundException ex)
        {
            throw new NotFoundException(ex.Message.Contains("DSP") ? nameof(Dsp) : nameof(Track), id);
        }

        var updated = await trackRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Track), id);
        return MapToDetail(updated);
    }

    private static TrackDetailResponse MapToDetail(Track track, string? artistNameOverride = null)
    {
        return new TrackDetailResponse
        {
            Id = track.Id,
            Title = track.Title,
            ArtistName = artistNameOverride ?? track.Artist?.Name ?? string.Empty,
            Isrc = track.Isrc,
            ReleaseDate = track.ReleaseDate,
            Genre = track.Genre,
            Status = track.Status.ToString(),
            Distributions = track.Distributions?.Select(d => new DistributionResponse
            {
                DspName = d.Dsp?.Name ?? string.Empty,
                SubmittedAt = d.SubmittedAt,
                Status = d.Status.ToString()
            }).ToList() ?? []
        };
    }
}
