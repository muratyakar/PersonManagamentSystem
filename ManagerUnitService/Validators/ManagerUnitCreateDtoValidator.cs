using FluentValidation;
using ManagerUnitService.DTOs;

namespace ManagerUnitService.Validators
{
    public class ManagerUnitCreateDtoValidator : AbstractValidator<ManagerUnitCreateDto>
    {
        public ManagerUnitCreateDtoValidator()
        {
            RuleFor(x => x.ManagerId)
                .NotEmpty().WithMessage("ManagerId is required.");

            RuleFor(x => x.UnitId)
                .NotEmpty().WithMessage("UnitId is required.");
        }
    }
}
