using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Interfaces;

namespace TrackManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtistsController(IArtistService artistService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<ArtistResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ArtistResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var artists = await artistService.GetAllAsync(cancellationToken);
        return Ok(artists);
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ArtistResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ArtistResponse>> Create(
        [FromBody] CreateArtistRequest request,
        CancellationToken cancellationToken)
    {
        var artist = await artistService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetAll), null, artist);
    }
}
