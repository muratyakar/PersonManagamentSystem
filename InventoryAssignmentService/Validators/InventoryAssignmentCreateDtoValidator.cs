using FluentValidation;
using InventoryAssignmentService.DTOs;

namespace InventoryAssignmentService.Validators
{
    public class InventoryAssignmentCreateDtoValidator : AbstractValidator<InventoryAssignmentCreateDto>
    {
        public InventoryAssignmentCreateDtoValidator()
        {
            RuleFor(x => x.AssignmentCode)
               .NotNull().WithMessage("Assignment code is required.");

            RuleFor(x => x.InventoryId)
                .NotNull().WithMessage("Inventory ID is required.")
                .GreaterThan(0).WithMessage("Inventory ID must be greater than zero.");

            RuleFor(x => x.AssignmentDate)
                .NotNull().WithMessage("Assignment date is required.");

            RuleFor(x => x.Description)
                .MaximumLength(250).WithMessage("Description must be at most 250 characters.");

            RuleFor(x => x.SerialNumber)
                .MaximumLength(50).WithMessage("Serial number must be at most 50 characters.");

            RuleFor(x => x.Brand)
                .MaximumLength(50).WithMessage("Brand must be at most 50 characters.");

            RuleFor(x => x.ImageUrl)
                .MaximumLength(255).WithMessage("Image URL must be at most 255 characters.");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).When(x => x.Price.HasValue)
                .WithMessage("Price must be non-negative.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).When(x => x.Quantity.HasValue)
                .WithMessage("Quantity must be greater than 0.");
        }
    }
}
