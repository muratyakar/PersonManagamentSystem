using CompensationService.Models;
using FluentValidation;

namespace CompensationService.Validators
{
    public class CompensationRequestValidator : AbstractValidator<CompensationRequest>
    {
        public CompensationRequestValidator()
        {
            RuleFor(x => x.PersonelId)
                .NotNull().WithMessage("PersonelId is required.");

            RuleFor(x => x.CompensationDate)
                .NotNull().WithMessage("CompensationDate is required.");

            RuleFor(x => x.Duration)
                .GreaterThanOrEqualTo(0).WithMessage("Duration must be 0 or more.")
                .When(x => x.Duration.HasValue);

            RuleFor(x => x.DurationHour)
                .GreaterThanOrEqualTo(0).WithMessage("DurationHour must be 0 or more.")
                .When(x => x.Duration.HasValue);

            RuleFor(x => x.DurationMinute)
                .InclusiveBetween(0, 59).WithMessage("DurationMinute must be between 0 and 59.")
                .When(x => x.Duration.HasValue);

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Description can be up to 500 characters.");
        }
    }
}
