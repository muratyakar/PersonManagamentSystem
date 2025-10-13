using DocumentControlListService.Models;
using FluentValidation;

namespace DocumentControlListService.Validators
{
    public class DocumentControlListRequestValidator : AbstractValidator<DocumentControlListRequest>
    {
        public DocumentControlListRequestValidator()
        {
            RuleFor(x => x.CreatedAt)
                .NotNull().WithMessage("Created date is required.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Created date cannot be in the future.");
        }
    }
}
