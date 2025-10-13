using FluentValidation;
using InventoryService.Models.Requests;

namespace InventoryService.Validators
{
    public class InventoryCreateRequestValidator : AbstractValidator<InventoryCreateRequest>
    {
        public InventoryCreateRequestValidator()
        {
            RuleFor(x => x.CompanyId)
               .GreaterThan(0).WithMessage("CompanyId must be greater than 0.");

            RuleFor(x => x.InventoryName)
                .NotEmpty().WithMessage("Inventory name is required.")
                .MaximumLength(100).WithMessage("Inventory name cannot exceed 100 characters.");

            RuleFor(x => x.UnitId)
                .GreaterThan(0).WithMessage("UnitId must be greater than 0.");

            RuleFor(x => x.Description)
                .MaximumLength(250).WithMessage("Description cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Description));

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be zero or greater.");

            RuleFor(x => x.CreatedBy)
                .GreaterThan(0).WithMessage("CreatedBy must be greater than 0.");
        }
    }
}
