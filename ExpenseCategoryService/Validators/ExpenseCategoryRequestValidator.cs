using ExpenseCategoryService.Models;
using FluentValidation;

namespace ExpenseCategoryService.Validators
{
    public class ExpenseCategoryRequestValidator : AbstractValidator<ExpenseCategoryRequest>
    {
        public ExpenseCategoryRequestValidator()
        {
            RuleFor(x => x.CategoryName)
                .NotEmpty().WithMessage("CategoryName is required.")
                .MaximumLength(50).WithMessage("CategoryName must be 50 characters.");

            RuleFor(x => x.Description)
                .MinimumLength(150).WithMessage("CategoryName must be 150 characters.");

            RuleFor(x => x.CompanyId)
                .GreaterThan(0).When(x => x.CompanyId.HasValue)
                .WithMessage("Company ID must be greater than 0.");
        }
    }
}
