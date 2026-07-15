using FluentValidation;
using TrackManagement.Application.DTOs;

namespace TrackManagement.Application.Validators;

public class CreateTrackRequestValidator : AbstractValidator<CreateTrackRequest>
{
    public CreateTrackRequestValidator()
    {
        RuleFor(x => x.Title).NotEmptyOrWhitespace().MaximumLength(300);
        RuleFor(x => x.ArtistId).GreaterThan(0);
        RuleFor(x => x.Isrc)
            .NotEmptyOrWhitespace()
            .MaximumLength(20)
            .Matches("^[A-Z]{2}[A-Z0-9]{3}\\d{2}\\d{5}$")
            .WithMessage("ISRC must be in format CCXXXYYNNNNN (e.g. USABC2400001).");
        RuleFor(x => x.ReleaseDate).NotEmpty();
        RuleFor(x => x.Genre).NotEmptyOrWhitespace().MaximumLength(100);
    }
}
