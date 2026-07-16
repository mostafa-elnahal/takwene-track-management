using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TrackManagement.Application.Interfaces;
using TrackManagement.Application.Services;
using TrackManagement.Application.Validators;

namespace TrackManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateArtistRequestValidator>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<ITrackService, TrackService>();
        return services;
    }
}
