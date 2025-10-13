using DepartmentUnitService.Models;
using FluentValidation;

namespace DepartmentUnitService.Validators
{
    public class DepartmentUnitRequestValidator : AbstractValidator<DepartmentUnitRequest>
    {
        public DepartmentUnitRequestValidator()
        {
            RuleFor(x => x.UnitName)
                .NotEmpty().WithMessage("UnitName field cannot be empty.")
                .MaximumLength(100).WithMessage("UnitName must be 100 characters or fewer.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description field cannot be empty.")
                .MaximumLength(250).WithMessage("Description must be 100 characters or fewer.");

            RuleFor(x => x.CreatedAt)
                .NotEmpty().WithMessage("CreatedAt is required.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("CreatedAt cannot be in the future.");
        }
    }
}
