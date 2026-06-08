using ProductsSystem.Common;

namespace ProductsSystem.BLL
{
    public interface IProductManager
    {
        Task<GeneralResult<IEnumerable<ProductReadDto>>> GetAllProductsAsync(ProductQueryDto query);
        Task<GeneralResult<ProductReadDto>> GetProductByIdAsync(int id);
        Task<GeneralResult<ProductReadDto>> CreateProductAsync(ProductCreateDto productCreateDto);
        Task<GeneralResult<ProductReadDto>> UpdateProductAsync(ProductEditDto productEditDto);
        Task<GeneralResult> DeleteProductAsync(int id);
    }
}