using DocumentGroupService.Models;
using FluentValidation;

namespace DocumentGroupService.Validators
{
    public class DocumentGroupRequestValidator : AbstractValidator<DocumentGroupRequest>
    {
        public DocumentGroupRequestValidator()
        {
            RuleFor(x => x.GroupName)
                .NotEmpty().WithMessage("Group name is required.")
                .MaximumLength(150).WithMessage("Group name must be 150 characters or less.");

            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(0).WithMessage("Order must be a non-negative number.");
        }
    }
}
