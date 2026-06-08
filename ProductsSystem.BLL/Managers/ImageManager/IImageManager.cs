using ProductsSystem.Common;

namespace ProductsSystem.BLL
{
    public interface IImageManager
    {
        Task<GeneralResult<ImageUploadResultDto>> UploadImageAsync(ImageUploadDto dto);
        Task<GeneralResult> SetProductImageAsync(int productId, ImageUploadDto dto);
        Task<GeneralResult> SetCategoryImageAsync(int categoryId, ImageUploadDto dto);
    }
}