using FluentValidation;

namespace TrackManagement.Application.Validators;

public static class ValidatorExtensions
{
    public static IRuleBuilderOptions<T, string> NotEmptyOrWhitespace<T>(
        this IRuleBuilder<T, string> ruleBuilder, string? message = null)
    {
        return ruleBuilder
            .Must(v => !string.IsNullOrWhiteSpace(v?.Trim()))
            .WithMessage(message ?? "'{PropertyName}' must not be empty or whitespace only.");
    }
}
