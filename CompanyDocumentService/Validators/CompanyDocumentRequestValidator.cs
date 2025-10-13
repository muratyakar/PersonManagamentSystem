using CompanyDocumentService.Models;
using FluentValidation;

namespace CompanyDocumentService.Validators
{
    public class CompanyDocumentRequestValidator : AbstractValidator<CompanyDocumentRequest>
    {
        public CompanyDocumentRequestValidator()
        {
            RuleFor(x => x.DocumentTypeId)
                .GreaterThan(0)
                .WithMessage("DocumentTypeId must be greater than 0.");

            RuleFor(x => x.CompanyId)
                .GreaterThan(0)
                .WithMessage("CompanyId must be greater than 0.");

            RuleFor(x => x.BranchId)
                .GreaterThan(0)
                .When(x => x.BranchId.HasValue)
                .WithMessage("BranchId must be greater than 0 when provided.");

            RuleFor(x => x.IsLocked)
                .NotNull()
                .WithMessage("IsLocked field must be specified.");
        }
    }
}
