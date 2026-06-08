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
    public class OrdersController : ControllerBase
    {
        private readonly IOrderManager _orderManager;
        public OrdersController(IOrderManager orderManager) { _orderManager = orderManager; }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpPost]
        public async Task<ActionResult<GeneralResult<OrderReadDto>>> PlaceOrder()
        {
            var result = await _orderManager.PlaceOrderAsync(UserId);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<GeneralResult<IEnumerable<OrderReadDto>>>> GetOrders()
            => Ok(await _orderManager.GetOrdersAsync(UserId));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GeneralResult<OrderReadDto>>> GetOrderById(int id)
        {
            var result = await _orderManager.GetOrderByIdAsync(UserId, id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }
    }
}