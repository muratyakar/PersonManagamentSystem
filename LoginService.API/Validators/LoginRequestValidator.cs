using FluentValidation;
using LoginService.Models;

namespace LoginService.Validators
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Username is required.")
                .MaximumLength(100).WithMessage("Username cannot exceed 100 character.");

            RuleFor(x => x.LoginTime)
                .NotEmpty().WithMessage("Login date is required.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Login date cannot be in the future.");
        }
    }
}
