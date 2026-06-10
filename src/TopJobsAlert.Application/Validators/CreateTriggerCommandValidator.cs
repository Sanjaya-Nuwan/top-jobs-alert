using FluentValidation;
using TopJobsAlert.Application.Features.Triggers.Commands;

namespace TopJobsAlert.Application.Validators;

public class CreateTriggerCommandValidator : AbstractValidator<CreateTriggerCommand>
{
    private static readonly string[] ValidFrequencies = ["every6hours", "every12hours", "daily"];

    public CreateTriggerCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Trigger name is required.")
            .MaximumLength(100);

        RuleFor(x => x.CategoryIds)
            .NotEmpty().WithMessage("At least one category must be selected.");

        RuleFor(x => x.FilterIds)
            .NotEmpty().WithMessage("At least one filter must be selected.");

        RuleFor(x => x.Frequency)
            .NotEmpty()
            .Must(f => ValidFrequencies.Contains(f.ToLowerInvariant()))
            .WithMessage("Frequency must be 'every6hours', 'every12hours', or 'daily'.");
    }
}
