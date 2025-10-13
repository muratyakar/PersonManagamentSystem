using FluentValidation;
using LicenseService.Models;

namespace LicenseService.Validations
{
    public class LicenseValidator : AbstractValidator<LicenseRequest>
    {
        public LicenseValidator()
        {
            RuleFor(x => x.LicenseName)
                .NotEmpty().WithMessage("License name is required.")
                .MaximumLength(100).WithMessage("License name must be 100 characters or less.");

            RuleFor(x => x.LicenseClass)
                .NotNull().WithMessage("License class is required.");

            RuleFor(x => x.Description)
                .MaximumLength(255).WithMessage("Description must be 255 characters or less."); 
        }
    }
}
