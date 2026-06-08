using FluentValidation;
using ProductsSystem.Common;
using ProductsSystem.DAL;

namespace ProductsSystem.BLL
{
    public class ProductManager : IProductManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<ProductCreateDto> _createValidator;
        private readonly IValidator<ProductEditDto> _editValidator;

        public ProductManager(
            IUnitOfWork unitOfWork,
            IValidator<ProductCreateDto> createValidator,
            IValidator<ProductEditDto> editValidator)
        {
            _unitOfWork = unitOfWork;
            _createValidator = createValidator;
            _editValidator = editValidator;
        }

        public async Task<GeneralResult<IEnumerable<ProductReadDto>>> GetAllProductsAsync(ProductQueryDto query)
        {
            var products = await _unitOfWork.ProductRepository.GetAllWithCategoryAsync();

            if (query.CategoryId.HasValue)
                products = products.Where(p => p.CategoryId == query.CategoryId.Value).ToList();

            if (!string.IsNullOrWhiteSpace(query.Name))
                products = products.Where(p => p.Title.Contains(query.Name, StringComparison.OrdinalIgnoreCase)).ToList();

            var paged = products
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(p => new ProductReadDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Price = p.Price,
                    Count = p.Count,
                    CategoryId = p.CategoryId,
                    Category = p.Category.Name
                }).ToList();

            return GeneralResult<IEnumerable<ProductReadDto>>.SuccessResult(paged);
        }

        public async Task<GeneralResult<ProductReadDto>> GetProductByIdAsync(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdWithCategoryAsync(id);
            if (product == null)
                return GeneralResult<ProductReadDto>.NotFound();

            var productReadDto = new ProductReadDto
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,
                CategoryId = product.CategoryId,
                Category = product.Category.Name
            };

            return GeneralResult<ProductReadDto>.SuccessResult(productReadDto);
        }

        public async Task<GeneralResult<ProductReadDto>> CreateProductAsync(ProductCreateDto productCreateDto)
        {
            var validationResult = await _createValidator.ValidateAsync(productCreateDto);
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
                return GeneralResult<ProductReadDto>.Fail(errors);
            }

            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(productCreateDto.CategoryId);
            if (category == null)
                return GeneralResult<ProductReadDto>.NotFound("Category not found.");

            var product = new Product
            {
                Title = productCreateDto.Title,
                Description = productCreateDto.Description,
                Price = productCreateDto.Price,
                Count = productCreateDto.Count,
                CategoryId = productCreateDto.CategoryId
            };

            _unitOfWork.ProductRepository.Insert(product);
            await _unitOfWork.SaveChangesAsync();

            var productReadDto = new ProductReadDto
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,
                CategoryId = product.CategoryId,
                Category = category.Name
            };

            return GeneralResult<ProductReadDto>.SuccessResult(productReadDto);
        }

        public async Task<GeneralResult<ProductReadDto>> UpdateProductAsync(ProductEditDto productEditDto)
        {
            var validationResult = await _editValidator.ValidateAsync(productEditDto);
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
                return GeneralResult<ProductReadDto>.Fail(errors);
            }

            var product = await _unitOfWork.ProductRepository.GetByIdAsync(productEditDto.Id);
            if (product == null)
                return GeneralResult<ProductReadDto>.NotFound();

            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(productEditDto.CategoryId);
            if (category == null)
                return GeneralResult<ProductReadDto>.NotFound("Category not found.");

            product.Title = productEditDto.Title;
            product.Description = productEditDto.Description;
            product.Price = productEditDto.Price;
            product.Count = productEditDto.Count;
            product.CategoryId = productEditDto.CategoryId;

            _unitOfWork.ProductRepository.Update(product);
            await _unitOfWork.SaveChangesAsync();

            var productReadDto = new ProductReadDto
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Count = product.Count,
                CategoryId = product.CategoryId,
                Category = category.Name
            };

            return GeneralResult<ProductReadDto>.SuccessResult(productReadDto);
        }

        public async Task<GeneralResult> DeleteProductAsync(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(id);
            if (product == null)
                return GeneralResult.NotFound();

            _unitOfWork.ProductRepository.Delete(product);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult("Product deleted successfully.");
        }
    }
}