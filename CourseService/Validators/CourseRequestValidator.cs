using CourseService.Models;
using FluentValidation;

namespace CourseService.Validators
{
    public class CourseRequestValidator : AbstractValidator<CourseRequest>
    {
        public CourseRequestValidator()
        {
            RuleFor(x => x.CourseName)
                .NotEmpty().WithMessage("Course name is required.")
                .MaximumLength(255);

            RuleFor(x => x.InstructorName)
                .MaximumLength(100);

            RuleFor(x => x.InstructorCompany)
                .MaximumLength(255);

            RuleFor(x => x.CourseLocation)
                .MaximumLength(255);

            RuleFor(x => x.Description)
                .MaximumLength(255);

            RuleFor(x => x.CourseType)
                .GreaterThan(0);

            RuleFor(x => x.ValidityMonth)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.CourseStartDate)
                .NotEmpty().WithMessage("Start date is required.");

            RuleFor(x => x.CourseEndDate)
                .GreaterThanOrEqualTo(x => x.CourseStartDate)
                .When(x => x.CourseStartDate != null && x.CourseEndDate != null)
                .WithMessage("End date must be after or equal to start date.");
        }
    }
}
