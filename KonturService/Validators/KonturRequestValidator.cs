using FluentValidation;
using KonturService.Models;

namespace KonturService.Validators
{
    public class KonturRequestValidator : AbstractValidator<KonturRequest>
    {
        public KonturRequestValidator()
        {
            RuleFor(x => x.CompanyId)
                .GreaterThan(0).WithMessage("CompanyId must be grater than 0.");

            RuleFor(x => x.TransactionDate)
                .NotEmpty().WithMessage("TransactionDate is required.");

            RuleFor(x => x.Description)
                .MaximumLength(50).WithMessage("Description must be 50 characters or fewer");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be a positive number.");

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0).WithMessage("TotalAmount must be a positive number.");

            RuleFor(x => x.KonturType)
                .IsInEnum().WithMessage("KonturType is not valid");

            RuleFor(x => x.ExpiryDate)
                .Must(date => !date.HasValue || date.Value > DateTime.MinValue)
                .WithMessage("ExpiryDate is invalid if provided.");
        }
    }
}
