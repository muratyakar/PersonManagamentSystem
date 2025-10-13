using CityService.Models;
using FluentValidation;

namespace CityService.Validators
{
    public class CityRequestValidator : AbstractValidator<CityRequest>
    {
        public CityRequestValidator()
        {
            RuleFor(x => x.CityCode)
                .NotEmpty().WithMessage("City code is required")
                .MaximumLength(50).WithMessage("City code must not exceed 50 characters.");

            RuleFor(x => x.CityName)
                .NotEmpty().WithMessage("City name is required.")
                .MaximumLength(100).WithMessage("City name must not exceed 100 characters. ");
        }
    }
}
