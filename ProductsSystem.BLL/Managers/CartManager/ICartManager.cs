using ProductsSystem.Common;

namespace ProductsSystem.BLL
{
    public interface ICartManager
    {
        Task<GeneralResult<CartReadDto>> GetCartAsync(string userId);
        Task<GeneralResult> AddToCartAsync(string userId, CartItemAddDto dto);
        Task<GeneralResult> UpdateCartItemAsync(string userId, CartItemUpdateDto dto);
        Task<GeneralResult> RemoveFromCartAsync(string userId, int productId);
    }
}