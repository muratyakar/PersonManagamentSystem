using FluentValidation;
using LoginsService.Core.DTO;

namespace LoginsService.Validators
{
    public class LoginRecordDtoValidator : AbstractValidator<LoginRecordDto>
    {
        public LoginRecordDtoValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Code cannot be empty.")
                .MaximumLength(50);

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("FullName cannot be empty.")
                .MaximumLength(100);

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("Role cannot be empty.");

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username cannot be empty.")
                .MaximumLength(50);

            RuleFor(x => x.Domain)
                .MaximumLength(100)
                .When(x => !string.IsNullOrEmpty(x.Domain));
        }
    }
}
