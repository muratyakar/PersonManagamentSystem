using FluentValidation;
using TaskService.DTOs;

namespace TaskService.Validators
{
    public class TaskCreateDtoValidator : AbstractValidator<TaskCreateDto>
    {
        public TaskCreateDtoValidator()
        {
            RuleFor(x => x.TaskCode)
                .NotEmpty().WithMessage("TaskCode is required.")
                .MaximumLength(50);

            RuleFor(x => x.TaskName)
                .NotEmpty().WithMessage("TaskName is required.")
                .MaximumLength(50);

            RuleFor(x => x.UpdatedAt)
                .NotEmpty().WithMessage("UpdatedAt is required.");
        }
    }
}
