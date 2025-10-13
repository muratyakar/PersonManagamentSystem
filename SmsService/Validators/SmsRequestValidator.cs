using FluentValidation;
using SmsService.Models;

namespace SmsService.Validators
{
    public class SmsRequestValidator : AbstractValidator<SmsRequest>
    {
        public SmsRequestValidator()
        {
            RuleFor(x => x.CompanyId)
                .NotNull().WithMessage("Company is required.");

            RuleFor(x => x.PersonelCount)
                .GreaterThanOrEqualTo(0).WithMessage("PersonelCount cannot be negative.")
                .When(x => x.PersonelCount.HasValue);

            RuleFor(x => x.CreditCount)
                .GreaterThanOrEqualTo(0).WithMessage("CreditCount cannot be negative.")
                .When(x => x.CreditCount.HasValue);

            RuleFor(x => x.SmsSentTime)
                .NotEmpty().WithMessage("SmsSentTime is required.");

            RuleFor(x => x.MessageContent)
                .MaximumLength(500).WithMessage("MessageContent must be 500 characters or less.");

            RuleFor(x => x.TrackingCode)
                .MaximumLength(20).WithMessage("TrackingCode must be 20 characters or less.");
        }
    }
}
