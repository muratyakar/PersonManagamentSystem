using AllowanceService.Models;
using FluentValidation;

namespace AllowanceService.Validators
{
    public class AllowanceRequestValidator : AbstractValidator<AllowanceRequest>
    {
        public AllowanceRequestValidator()
        {
            RuleFor(x => x.Type)
                .NotEmpty().WithMessage("Ödenek türü boş olamaz.")
                .MaximumLength(100).WithMessage("Ödenek türü en fazla 50 karakter olabilir.");

            RuleFor(x => x.Amount)
                .NotNull().WithMessage("Tutar boş olamaz.")
                .GreaterThan(0).WithMessage("Tutar sıfırdan büyük olmalıdır.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");

            RuleFor(x => x.FirmId)
                .NotNull().WithMessage("Firma bilgisi boş olamaz");

            RuleFor(x => x.BranchId)
                .NotNull().WithMessage("Şube bilgisi boş olamaz.");

            RuleFor(x => x.PersonelId)
                .NotNull().WithMessage("Personel bilgisi boş olamaz.");

            RuleFor(x => x.Date)
                .NotNull().WithMessage("Tarih bilgisi boş olamaz.")
                .LessThanOrEqualTo(DateTime.Today).WithMessage("Tarih bugünden ileri olamaz.");

            RuleFor(x => x.EmailStatus)
                .MaximumLength(20).WithMessage("Mail durumu en fazla 20 karakter olabilir.");
        }
    }
}
