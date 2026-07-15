using FluentValidation;
using TrackManagement.Application.DTOs;
using TrackManagement.Domain;

namespace TrackManagement.Application.Validators;

public class UpdateStatusRequestValidator : AbstractValidator<UpdateStatusRequest>
{
    public UpdateStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .NotEmptyOrWhitespace()
            .Must(value => Enum.TryParse<TrackStatus>(value, ignoreCase: true, out _))
            .WithMessage($"Status must be one of: {string.Join(", ", Enum.GetNames<TrackStatus>())}.");
    }
}
