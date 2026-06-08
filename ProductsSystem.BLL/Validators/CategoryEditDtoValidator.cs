using FluentValidation;

namespace ProductsSystem.BLL
{
    public class CategoryEditDtoValidator : AbstractValidator<CategoryEditDto>
    {
        public CategoryEditDtoValidator()
        {
            RuleFor(c => c.Id)
                .GreaterThan(0)
                    .WithMessage("Id must be greater than 0.")
                    .WithErrorCode("ERR-01");

            RuleFor(c => c.Name)
                .NotEmpty()
                    .WithMessage("Name is required.")
                    .WithErrorCode("ERR-02")
                .MinimumLength(2)
                    .WithMessage("Name must be at least 2 characters.")
                    .WithErrorCode("ERR-03")
                .MaximumLength(50)
                    .WithMessage("Name must not exceed 50 characters.")
                    .WithErrorCode("ERR-04");
        }
    }
}
