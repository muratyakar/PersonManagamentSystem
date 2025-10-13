using DocumentApprovalService.Models;
using FluentValidation;

namespace DocumentApprovalService.Validators
{
    public class DocumentApprovalRequestValidator : AbstractValidator<DocumentApprovalRequest>
    {
        public DocumentApprovalRequestValidator()
        {
            RuleFor(x => x.CompanyId)
                .NotNull().WithMessage("Firma bilgisi zorunludur.");

            RuleFor(x => x.BranchId)
                .NotNull().WithMessage("Şube bilgisi zorunludur.");

            RuleFor(x => x.DepartmentId)
                .NotNull().WithMessage("Departman bilgisi zorunludur.");

            RuleFor(x => x.PersonelId)
                .NotNull().WithMessage("Personel bilgisi zorunludur.");

            RuleFor(x => x.DocumentTypeId)
                .NotEmpty().WithMessage("Belge türü boş bırakılmaz.");

            RuleFor(x => x.ApprovalText)
                .MaximumLength(300).WithMessage("Onay metni en fazla 300 karakter olabilir.");
        }
    }
}
