using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductsSystem.BLL;
using ProductsSystem.Common;
using System.Security.Claims;

namespace ProductsSystem.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartManager _cartManager;
        public CartController(ICartManager cartManager) { _cartManager = cartManager; }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<ActionResult<GeneralResult<CartReadDto>>> GetCart()
            => Ok(await _cartManager.GetCartAsync(UserId));

        [HttpPost]
        public async Task<ActionResult<GeneralResult>> AddToCart([FromBody] CartItemAddDto dto)
        {
            var result = await _cartManager.AddToCartAsync(UserId, dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPut]
        public async Task<ActionResult<GeneralResult>> UpdateCart([FromBody] CartItemUpdateDto dto)
        {
            var result = await _cartManager.UpdateCartItemAsync(UserId, dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpDelete("{productId:int}")]
        public async Task<ActionResult<GeneralResult>> RemoveFromCart(int productId)
        {
            var result = await _cartManager.RemoveFromCartAsync(UserId, productId);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }
    }
}