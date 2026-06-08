using FluentValidation;
using ProductsSystem.DAL;

namespace ProductsSystem.BLL
{
    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductCreateDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(p => p.Title)
                .NotEmpty()
                    .WithMessage("Title is required.")
                    .WithErrorCode("ERR-01")
                .MinimumLength(2)
                    .WithMessage("Title must be at least 2 characters.")
                    .WithErrorCode("ERR-02")
                .MaximumLength(100)
                    .WithMessage("Title must not exceed 100 characters.")
                    .WithErrorCode("ERR-03")
                .MustAsync(CheckTitleIsUnique)
                    .WithMessage("A product with this title already exists.")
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

        private async Task<bool> CheckTitleIsUnique(string title, CancellationToken cancellationToken)
        {
            var products = await _unitOfWork.ProductRepository.GetAllAsync();
            return !products.Any(p => p.Title == title);
        }
    }
}
