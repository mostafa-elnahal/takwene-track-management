using TrackManagement.Application.DTOs;
using TrackManagement.Domain;

namespace TrackManagement.Application.Interfaces;

public interface ITrackService
{
    Task<TrackDetailResponse> CreateAsync(CreateTrackRequest request, CancellationToken cancellationToken = default);
    Task<List<TrackListItemResponse>> GetAllAsync(int? artistId, string? genre, TrackStatus? status, CancellationToken cancellationToken = default);
    Task<TrackDetailResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TrackDetailResponse> UpdateStatusAsync(int id, UpdateStatusRequest request, CancellationToken cancellationToken = default);
    Task<TrackDetailResponse> DistributeAsync(int id, DistributeRequest request, CancellationToken cancellationToken = default);
}
