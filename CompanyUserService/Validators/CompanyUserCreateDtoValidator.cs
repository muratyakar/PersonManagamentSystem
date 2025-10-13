using CompanyUserService.DTOs;
using FluentValidation;

namespace CompanyUserService.Validators
{
    public class CompanyUserCreateDtoValidator : AbstractValidator<CompanyUserCreateDto>
    {
        public CompanyUserCreateDtoValidator()
        {
            RuleFor(x => x.UpdatedAt)
                .NotEmpty().WithMessage("UpdatedAt is required.");

            RuleFor(x => x.IsLocked)
                .NotNull().WithMessage("IsLocked field must be provided.");

            RuleFor(x => x.IsDeleted)
                .NotNull().WithMessage("IsDeleted field must be provided.");
        }
    }
}
