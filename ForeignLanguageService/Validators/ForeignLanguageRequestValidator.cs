using FluentValidation;
using ForeignLanguageService.Models;

namespace ForeignLanguageService.Validators
{
    public class ForeignLanguageRequestValidator : AbstractValidator<ForeignLanguageRequest>
    {
        public ForeignLanguageRequestValidator()
        {
            RuleFor(x => x.LanguageCode)
              .NotEmpty().WithMessage("Language code is required.")
              .MaximumLength(20);

            RuleFor(x => x.LanguageName)
                .NotEmpty().WithMessage("Language name is required.")
                .MaximumLength(50);

            RuleFor(x => x.Description)
                .MaximumLength(250);
        }
    }
}
