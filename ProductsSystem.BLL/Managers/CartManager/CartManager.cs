using ProductsSystem.Common;
using ProductsSystem.DAL;

namespace ProductsSystem.BLL
{
    public class CartManager : ICartManager
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<CartReadDto>> GetCartAsync(string userId)
        {
            var cart = await _unitOfWork.CartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
                return GeneralResult<CartReadDto>.SuccessResult(new CartReadDto());

            var cartReadDto = MapToCartReadDto(cart);
            return GeneralResult<CartReadDto>.SuccessResult(cartReadDto);
        }

        public async Task<GeneralResult> AddToCartAsync(string userId, CartItemAddDto dto)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(dto.ProductId);
            if (product == null)
                return GeneralResult.NotFound("Product not found.");

            if (dto.Quantity <= 0)
                return GeneralResult.Fail("Quantity must be greater than 0.");

            var cart = await _unitOfWork.CartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _unitOfWork.CartRepository.Insert(cart);
                await _unitOfWork.SaveChangesAsync();
            }

            var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == dto.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
            }
            else
            {
                cart.CartItems.Add(new CartItem
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                });
            }

            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult("Item added to cart.");
        }

        public async Task<GeneralResult> UpdateCartItemAsync(string userId, CartItemUpdateDto dto)
        {
            if (dto.Quantity <= 0)
                return GeneralResult.Fail("Quantity must be greater than 0.");

            var cart = await _unitOfWork.CartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
                return GeneralResult.NotFound("Cart not found.");

            var item = cart.CartItems.FirstOrDefault(ci => ci.ProductId == dto.ProductId);
            if (item == null)
                return GeneralResult.NotFound("Item not found in cart.");

            item.Quantity = dto.Quantity;
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult("Cart updated.");
        }

        public async Task<GeneralResult> RemoveFromCartAsync(string userId, int productId)
        {
            var cart = await _unitOfWork.CartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
                return GeneralResult.NotFound("Cart not found.");

            var item = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);
            if (item == null)
                return GeneralResult.NotFound("Item not found in cart.");

            cart.CartItems.Remove(item);
            await _unitOfWork.SaveChangesAsync();
            return GeneralResult.SuccessResult("Item removed from cart.");
        }

        private CartReadDto MapToCartReadDto(Cart cart)
        {
            var items = cart.CartItems.Select(ci => new CartItemReadDto
            {
                ProductId = ci.ProductId,
                ProductTitle = ci.Product.Title,
                ProductImageUrl = ci.Product.ImageUrl,
                UnitPrice = ci.Product.Price,
                Quantity = ci.Quantity
            }).ToList();

            return new CartReadDto
            {
                Id = cart.Id,
                Items = items,
                Total = items.Sum(i => i.SubTotal)
            };
        }
    }
}