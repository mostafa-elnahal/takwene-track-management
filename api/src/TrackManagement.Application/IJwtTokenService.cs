using System.Security.Claims;

namespace TrackManagement.Application;

public interface IJwtTokenService
{
    string GenerateToken(string username, IEnumerable<Claim>? additionalClaims = null);
}
