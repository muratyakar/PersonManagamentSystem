using FluentValidation;
using SmsDetailService.Models;

namespace SmsDetailService.Validators
{
    public class SmsDetailRequestValidator : AbstractValidator<SmsDetailRequest>
    {
        public SmsDetailRequestValidator()
        {
            RuleFor(x => x.PersonelId)
                .NotNull().WithMessage("Personel ID boş olamaz.")
                .GreaterThan(0).WithMessage("Personel ID pozitif bir değer olmalıdır.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Telefon Numarası boş olamaz.")
                .Matches(@"^\+?\d{10, 15}$").WithMessage("Telefon numarası geçerli formatta olmalıdır.");

            RuleFor(x => x.SendAt)
                .NotNull().WithMessage("Tarih Alanı boş olamaz.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Tarih bugünden ileri bir tarih olamaz.");
        }
    }
}
