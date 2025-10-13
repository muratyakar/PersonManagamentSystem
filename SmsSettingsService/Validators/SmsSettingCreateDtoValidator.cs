using FluentValidation;
using SmsSettingsService.DTOs;

namespace SmsSettingsService.Validators
{
    public class SmsSettingCreateDtoValidator : AbstractValidator<SmsSettingCreateDto>
    {
        public SmsSettingCreateDtoValidator()
        {
            RuleFor(x => x.CompanyId)
                    .NotNull().WithMessage("CompanyId is required.")
                    .GreaterThan(0).WithMessage("CompanyId must be greater than 0.");

            RuleFor(x => x.CreditsLoaded)
                    .GreaterThanOrEqualTo(0).When(x => x.CreditsLoaded.HasValue)
                    .WithMessage("CreditsLoaded must be 0 or more.");

            RuleFor(x => x.CreditsUsed)
                    .GreaterThanOrEqualTo(0).When(x => x.CreditsUsed.HasValue)
                    .WithMessage("CreditsUsed must be 0 or more.");

            RuleFor(x => x.CreditsRemaining)
                    .GreaterThanOrEqualTo(0).When(x => x.CreditsRemaining.HasValue)
                    .WithMessage("CreditsRemaining must be 0 or more.");

            RuleFor(x => x.SmsUser)
                    .MaximumLength(500).WithMessage("SmsUser can have max 500 characters.");

            RuleFor(x => x.SmsPassword)
                    .MaximumLength(500).WithMessage("SmsPassword can have max 500 characters.");

            RuleFor(x => x.SmsOr)
                    .MaximumLength(100).WithMessage("SmsOr can have max 100 characters.");

            RuleFor(x => x.SmsOriginator)
                .MaximumLength(500).WithMessage("SmsOriginator can have max 100 characters.");
        }
    }
}
