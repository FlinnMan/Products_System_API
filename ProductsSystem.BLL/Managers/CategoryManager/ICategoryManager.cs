using ProductsSystem.Common;

namespace ProductsSystem.BLL
{
    public interface ICategoryManager
    {
        Task<GeneralResult<IEnumerable<CategoryReadDto>>> GetAllCategoriesAsync();
        Task<GeneralResult<CategoryReadDto>> GetCategoryByIdAsync(int id);
        Task<GeneralResult<CategoryReadDto>> CreateCategoryAsync(CategoryCreateDto categoryCreateDto);
        Task<GeneralResult<CategoryReadDto>> UpdateCategoryAsync(CategoryEditDto categoryEditDto);
        Task<GeneralResult> DeleteCategoryAsync(int id);
    }
}