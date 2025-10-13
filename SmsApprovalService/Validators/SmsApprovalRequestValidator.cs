using FluentValidation;
using SmsApprovalService.Models;

namespace SmsApprovalService.Validators
{
    public class SmsApprovalRequestValidator : AbstractValidator<SmsApprovalRequest>
    {
        public SmsApprovalRequestValidator()
        {
            RuleFor(x => x.PersonelId)
                .NotNull().WithMessage("PersonelId is required");

            RuleFor(x => x.Message)
                .NotEmpty().WithMessage("Message content cannot be empty.")
                .MaximumLength(500).WithMessage("Message cannot exceed 500 characters.");

            RuleFor(x => x.SentTime)
                .NotNull().WithMessage("SentTime is required.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("SendTime cannot be in the future.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("PhoneNumber is required.")
                .Matches(@"^\+?\d{10,15}$").WithMessage("PhoneNumber must be in a valid international format.");
        }
    }
}
