using System.Security.Claims;

namespace TrackManagement.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(string username, IEnumerable<Claim>? additionalClaims = null);
}
