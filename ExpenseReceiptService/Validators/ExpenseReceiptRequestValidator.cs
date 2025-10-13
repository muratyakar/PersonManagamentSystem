using ExpenseReceiptService.Models.Requests;
using FluentValidation;

namespace ExpenseReceiptService.Validators
{
    public class ExpenseReceiptRequestValidator : AbstractValidator<ExpenseReceiptRequest>
    {
        public ExpenseReceiptRequestValidator()
        {
            RuleFor(x => x.ExpenseCode)
                .NotEmpty().WithMessage("ExpenseCode is required.");

            RuleFor(x => x.ExpenseTypeId)
               .GreaterThan(0).WithMessage("ExpenseTypeId must be greater than 0.");

            RuleFor(x => x.CategoryId)
               .GreaterThan(0).WithMessage("CategoryId must be greater than 0.");

            RuleFor(x => x.ReceiptDate)
               .NotEmpty().WithMessage("ReceiptDate is required.")
               .LessThanOrEqualTo(DateTime.Now).WithMessage("ReceiptDate cannot be in the future.");

            RuleFor(x => x.ReceiptAmount)
              .GreaterThan(0).WithMessage("ReceiptAmount must be greater than 0.");

            RuleFor(x => x.TaxRate)
              .GreaterThanOrEqualTo(0).WithMessage("TaxRate cannot be negative.");

            RuleFor(x => x.Description)
                .MaximumLength(200).WithMessage("Description must not exceed 200 characters.");
        }
    }
}
