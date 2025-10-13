using DebitService.Models;
using FluentValidation;

namespace DebitService.Validators
{
    public class DebitRequestValidator : AbstractValidator<DebitRequest>
    {
        public DebitRequestValidator()
        {
            RuleFor(x => x.PersonelId)
                .NotNull()
                .WithMessage("Personel bilgisi boş bırakılmaz.");

            RuleFor(x => x.Amount)
                .NotNull()
                .WithMessage("Tutar boş bırakılmaz.")
                .GreaterThan(0)
                .WithMessage("Tutar 0'dan büyük olmalıdır.");

            RuleFor(x => x.Description)
                .MaximumLength(250)
                .WithMessage("Açıklama en fazla 250 karakter olmalıdır.");

            RuleFor(x => x.Date)
                .NotNull()
                .WithMessage("Tarih boş bırakılmaz.")
                .LessThanOrEqualTo(DateTime.Today)
                .WithMessage("Tarih bugünden ileri olamaz.");
        }
    }
}
