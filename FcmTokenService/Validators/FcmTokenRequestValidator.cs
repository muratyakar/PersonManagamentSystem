using FcmTokenService.Models;
using FluentValidation;

namespace FcmTokenService.Validators
{
    public class FcmTokenRequestValidator : AbstractValidator<FcmTokenRequest>
    {
        public FcmTokenRequestValidator()
        {
            RuleFor(x => x.PersonelId)
                .NotNull().WithMessage("Personel ID boş olamaz.")
                .GreaterThan(0).WithMessage("Personel ID pozitif olmalıdır.");

            RuleFor(x => x.FcmTokenValue)
                .NotEmpty().WithMessage("FCM token değeri boş olamaz.")
                .MaximumLength(255).WithMessage("FCM token en fazla 255 karakter olmalıdır.");
        }
    }
}
