using DocumentControlTypeService.Models;
using FluentValidation;

namespace DocumentControlTypeService.Validators
{
    public class DocumentControlTypeRequestValidator : AbstractValidator<DocumentControlTypeRequest>
    {
        public DocumentControlTypeRequestValidator()
        {
            RuleFor(x => x.ControlTypeName)
                .NotEmpty().WithMessage("ControlTypeName is required.")
                .MaximumLength(100).WithMessage("ControlTypeName must be 100 characters or less.");
        }
    }
}
