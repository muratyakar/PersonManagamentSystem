using FluentValidation;
using InventoryUnit.Models;

namespace InventoryUnit.Validators
{
    public class InventoryUnitRequestValidator : AbstractValidator<InventoryUnitRequest>
    {
        public InventoryUnitRequestValidator()
        {
            RuleFor(x => x.UnitName)
                .NotEmpty().WithMessage("Unit name is required.")
                .MaximumLength(20).WithMessage("Unit name must not exceed 20 characters.");

            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Order must be zero or a positive number.")
                .When(x => x.Order.HasValue);
        }
    }
}
