using Microsoft.AspNetCore.Hosting;
using ProductsSystem.Common;
using ProductsSystem.DAL;

namespace ProductsSystem.BLL
{
    public class ImageManager : IImageManager
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public ImageManager(IUnitOfWork unitOfWork, IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _env = env;
        }

        public async Task<GeneralResult<ImageUploadResultDto>> UploadImageAsync(ImageUploadDto dto)
        {
            var url = await SaveFileAsync(dto);
            if (url == null) return GeneralResult<ImageUploadResultDto>.Fail("Invalid file.");
            return GeneralResult<ImageUploadResultDto>.SuccessResult(new ImageUploadResultDto { ImageUrl = url });
        }

        public async Task<GeneralResult> SetProductImageAsync(int productId, ImageUploadDto dto)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(productId);
            if (product == null) return GeneralResult.NotFound("Product not found.");
            var url = await SaveFileAsync(dto);
            if (url == null) return GeneralResult.Fail("Invalid file.");
            product.ImageUrl = url;
            _unitOfWork.ProductRepository.Update(product);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult("Product image updated.");
        }

        public async Task<GeneralResult> SetCategoryImageAsync(int categoryId, ImageUploadDto dto)
        {
            var category = await _unitOfWork.CategoryRepository.GetByIdAsync(categoryId);
            if (category == null) return GeneralResult.NotFound("Category not found.");
            var url = await SaveFileAsync(dto);
            if (url == null) return GeneralResult.Fail("Invalid file.");
            category.ImageUrl = url;
            _unitOfWork.CategoryRepository.Update(category);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult("Category image updated.");
        }

        private async Task<string?> SaveFileAsync(ImageUploadDto dto)
        {
            var file = dto.File;
            if (file == null || file.Length == 0) return null;
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowed.Contains(ext)) return null;
            var uploadsFolder = Path.Combine(_env.WebRootPath ?? "wwwroot", "images");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = $"{Guid.NewGuid()}{ext}";
            using var stream = new FileStream(Path.Combine(uploadsFolder, fileName), FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/images/{fileName}";
        }
    }
}