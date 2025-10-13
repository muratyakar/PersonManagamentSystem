using FluentValidation;
using WorkScheduleService.Models;
using WorkScheduleService.Utils;

namespace WorkScheduleService.Validators
{
    public class WorkScheduleRequestValidator : AbstractValidator<WorkScheduleRequest>
    {
        public WorkScheduleRequestValidator()
        {
            RuleFor(x => x.CompanyId)
                .NotNull().WithMessage("Company is required.");

            RuleFor(x => x.BranchId)
                .NotNull().WithMessage("Branch is required.");

            RuleFor(x => x.DepartmentId)
                .NotNull().WithMessage("DepartmentId is required.");

            RuleFor(x => x.Description)
                .Must(x => StringHelper.IsValidLength(x, 250))
                .When(x => x.Description != null)
                .WithMessage("Description too long (max 250 characters).");

            RuleFor(x => x.CreatedAt)
                .Must(DateHelper.IsValidDate)
                .WithMessage("Invalid created date.");
        }
    }
}
