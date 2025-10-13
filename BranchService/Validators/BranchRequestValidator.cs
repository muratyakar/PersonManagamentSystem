using BranchService.Models;
using FluentValidation;

namespace BranchService.Validators
{
    public class BranchRequestValidator : AbstractValidator<BranchRequest>
    {
        public BranchRequestValidator()
        {
            RuleFor(x => x.BranchName)
                .NotEmpty().WithMessage("Branch name is required.")
                .MaximumLength(100).WithMessage("Branch name cannot exceed 100 characters.");


            RuleFor(x => x.CompanyId)
                .GreaterThan(0).WithMessage("Company ID must be greater than zero.");
        }
    }
}
