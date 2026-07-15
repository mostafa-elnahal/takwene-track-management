using FluentValidation;
using TrackManagement.Application.DTOs;

namespace TrackManagement.Application.Validators;

public class CreateArtistRequestValidator : AbstractValidator<CreateArtistRequest>
{
    public CreateArtistRequestValidator()
    {
        RuleFor(x => x.Name).NotEmptyOrWhitespace().MaximumLength(200);
        RuleFor(x => x.Email).NotEmptyOrWhitespace().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Country).NotEmptyOrWhitespace().MaximumLength(100);
    }
}
