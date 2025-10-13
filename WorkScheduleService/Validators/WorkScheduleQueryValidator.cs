using FluentValidation;
using WorkScheduleService.Models;

namespace WorkScheduleService.Validators
{
    public class WorkScheduleQueryValidator : AbstractValidator<WorkScheduleQueryRequest>
    {
        public WorkScheduleQueryValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0).WithMessage("Page must be greater than 0");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100");

            RuleFor(x => x.Search)
                .MaximumLength(200).WithMessage("Search text is too long");
        }
    }
}
