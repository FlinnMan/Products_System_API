using FluentValidation;

namespace ProductsSystem.BLL
{
    public class ProductEditDtoValidator : AbstractValidator<ProductEditDto>
    {
        public ProductEditDtoValidator()
        {
            RuleFor(p => p.Id)
                .GreaterThan(0)
                    .WithMessage("Id must be greater than 0.")
                    .WithErrorCode("ERR-01");

            RuleFor(p => p.Title)
                .NotEmpty()
                    .WithMessage("Title is required.")
                    .WithErrorCode("ERR-02")
                .MinimumLength(2)
                    .WithMessage("Title must be at least 2 characters.")
                    .WithErrorCode("ERR-03")
                .MaximumLength(100)
                    .WithMessage("Title must not exceed 100 characters.")
                    .WithErrorCode("ERR-04");

            RuleFor(p => p.Price)
                .GreaterThan(0)
                    .WithMessage("Price must be greater than 0.")
                    .WithErrorCode("ERR-05");

            RuleFor(p => p.Count)
                .GreaterThanOrEqualTo(0)
                    .WithMessage("Count must be 0 or more.")
                    .WithErrorCode("ERR-06");

            RuleFor(p => p.CategoryId)
                .GreaterThan(0)
                    .WithMessage("CategoryId must be greater than 0.")
                    .WithErrorCode("ERR-07");
        }
    }
}
