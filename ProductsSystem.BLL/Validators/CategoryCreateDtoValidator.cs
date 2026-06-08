using FluentValidation;
using ProductsSystem.DAL;

namespace ProductsSystem.BLL
{
    public class CategoryCreateDtoValidator : AbstractValidator<CategoryCreateDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryCreateDtoValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(c => c.Name)
                .NotEmpty()
                    .WithMessage("Name is required.")
                    .WithErrorCode("ERR-01")
                .MinimumLength(2)
                    .WithMessage("Name must be at least 2 characters.")
                    .WithErrorCode("ERR-02")
                .MaximumLength(50)
                    .WithMessage("Name must not exceed 50 characters.")
                    .WithErrorCode("ERR-03")
                .MustAsync(CheckNameIsUnique)
                    .WithMessage("A category with this name already exists.")
                    .WithErrorCode("ERR-04");
        }

        private async Task<bool> CheckNameIsUnique(string name, CancellationToken cancellationToken)
        {
            var categories = await _unitOfWork.CategoryRepository.GetAllAsync();
            return !categories.Any(c => c.Name == name);
        }
    }
}
