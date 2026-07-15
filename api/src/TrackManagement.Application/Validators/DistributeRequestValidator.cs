using FluentValidation;
using TrackManagement.Application.DTOs;

namespace TrackManagement.Application.Validators;

public class DistributeRequestValidator : AbstractValidator<DistributeRequest>
{
    public DistributeRequestValidator()
    {
        RuleFor(x => x.DspIds)
            .NotNull()
            .Must(ids => ids.Count > 0)
            .WithMessage("At least one DSP ID must be provided.")
            .Must(ids => ids.All(id => id > 0))
            .WithMessage("All DSP IDs must be greater than 0.");
    }
}
