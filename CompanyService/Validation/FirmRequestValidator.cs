using CompanyService.Models.Requests;
using FluentValidation;

namespace CompanyService.Validation
{
    public class FirmRequestValidator : AbstractValidator<CreateFirmRequest>
    {
        public FirmRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(150);

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(250);

            RuleFor(x => x.CityId)
                .NotEmpty().WithMessage("City is required.");

            RuleFor(x => x.Phone)
                .MaximumLength(50);

            RuleFor(x => x.Email)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email))
                .WithMessage("E-mail format is not valid.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Fee must be 0 or greater.");

        }
    }
}
