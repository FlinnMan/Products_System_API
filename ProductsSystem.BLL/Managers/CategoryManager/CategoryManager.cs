using FluentValidation;
using ProductsSystem.Common;
using ProductsSystem.DAL;

namespace ProductsSystem.BLL
{
    public class CategoryManager : ICategoryManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CategoryCreateDto> _createValidator;
        private readonly IValidator<CategoryEditDto> _editValidator;

        public CategoryManager(
            IUnitOfWork unitOfWork,
            IValidator<CategoryCreateDto> createValidator,
            IValidator<CategoryEditDto> editValidator)
        {
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _editValidator = editValidator;
        }

        public async Task<GeneralResult<IEnumerable<CategoryReadDto>>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.CategoryRepository.GetAllAsync();
            var result = categories.Select(c => new CategoryReadDto
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();

            return GeneralResult<IEnumerable<CategoryReadDto>>.SuccessResult(result);
        }

        public async Task<GeneralResult<CategoryReadDto>> GetCategoryByIdAsync(int id)
        {
            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(id);
            if (category == null)
                return GeneralResult<CategoryReadDto>.NotFound();

            var categoryReadDto = new CategoryReadDto
            {
                Id = category.Id,
                Name = category.Name
            };

            return GeneralResult<CategoryReadDto>.SuccessResult(categoryReadDto);
        }

        public async Task<GeneralResult<CategoryReadDto>> CreateCategoryAsync(CategoryCreateDto categoryCreateDto)
        {
            var validationResult = await _createValidator.ValidateAsync(categoryCreateDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => new Errors
                        {
                            Code = e.ErrorCode,
                            Description = e.ErrorMessage
                        }).ToList()
                    );
                return GeneralResult<CategoryReadDto>.Fail(errors);
            }

            var category = new Category
            {
                Name = categoryCreateDto.Name
            };

            _unitOfWork.CategoryRepository.Insert(category);
            await _unitOfWork.SaveChangesAsync();

            var categoryReadDto = new CategoryReadDto
            {
                Id = category.Id,
                Name = category.Name
            };

            return GeneralResult<CategoryReadDto>.SuccessResult(categoryReadDto);
        }

        public async Task<GeneralResult<CategoryReadDto>> UpdateCategoryAsync(CategoryEditDto categoryEditDto)
        {
            var validationResult = await _editValidator.ValidateAsync(categoryEditDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => new Errors
                        {
                            Code = e.ErrorCode,
                            Description = e.ErrorMessage
                        }).ToList()
                    );
                return GeneralResult<CategoryReadDto>.Fail(errors);
            }

            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(categoryEditDto.Id);
            if (category == null)
                return GeneralResult<CategoryReadDto>.NotFound();

            category.Name = categoryEditDto.Name;

            _unitOfWork.CategoryRepository.Update(category);
            await _unitOfWork.SaveChangesAsync();

            var categoryReadDto = new CategoryReadDto
            {
                Id = category.Id,
                Name = category.Name
            };

            return GeneralResult<CategoryReadDto>.SuccessResult(categoryReadDto);
        }

        public async Task<GeneralResult> DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(id);
            if (category == null)
                return GeneralResult.NotFound();

            _unitOfWork.CategoryRepository.Delete(category);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult("Category deleted successfully.");
        }
    }
}
