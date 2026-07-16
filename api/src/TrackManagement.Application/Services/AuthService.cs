using FluentValidation;
using TrackManagement.Application.DTOs;
using TrackManagement.Application.Interfaces;

namespace TrackManagement.Application.Services;

public class AuthService(
    IValidator<LoginRequest> validator,
    IJwtTokenService jwtTokenService) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        // NOTE: Demo-only — no credential verification
        var token = jwtTokenService.GenerateToken(request.Username);
        return new LoginResponse { Token = token };
    }
}
