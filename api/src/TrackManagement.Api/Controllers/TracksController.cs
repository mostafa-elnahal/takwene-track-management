using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Interfaces;
using TrackManagement.Domain;

namespace TrackManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TracksController(ITrackService trackService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<TrackListItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<TrackListItemResponse>>> GetAll(
        [FromQuery] int? artistId,
        [FromQuery] string? genre,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        TrackStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<TrackStatus>(status, ignoreCase: true, out var trackStatus))
                throw new ValidationException(new[]
                {
                    new ValidationFailure("status",
                        "Status must be Draft, Submitted, or Distributed.")
                });

            parsedStatus = trackStatus;
        }

        var tracks = await trackService.GetAllAsync(artistId, genre, parsedStatus, cancellationToken);
        return Ok(tracks);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TrackDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrackDetailResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var track = await trackService.GetByIdAsync(id, cancellationToken);
        return Ok(track);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(TrackDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TrackDetailResponse>> Create(
        [FromBody] CreateTrackRequest request,
        CancellationToken cancellationToken)
    {
        var track = await trackService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = track.Id }, track);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize]
    [ProducesResponseType(typeof(TrackDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrackDetailResponse>> UpdateStatus(
        int id,
        [FromBody] UpdateStatusRequest request,
        CancellationToken cancellationToken)
    {
        var track = await trackService.UpdateStatusAsync(id, request, cancellationToken);
        return Ok(track);
    }

    [HttpPost("{id:int}/distribute")]
    [Authorize]
    [ProducesResponseType(typeof(TrackDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrackDetailResponse>> Distribute(
        int id,
        [FromBody] DistributeRequest request,
        CancellationToken cancellationToken)
    {
        var track = await trackService.DistributeAsync(id, request, cancellationToken);
        return Ok(track);
    }
}
