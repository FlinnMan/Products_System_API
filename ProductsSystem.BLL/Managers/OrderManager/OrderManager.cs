using ProductsSystem.Common;
using ProductsSystem.DAL;

namespace ProductsSystem.BLL
{
    public class OrderManager : IOrderManager
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<OrderReadDto>> PlaceOrderAsync(string userId)
        {
            var cart = await _unitOfWork.CartRepository.GetCartByUserIdAsync(userId);
            if (cart == null || !cart.CartItems.Any())
                return GeneralResult<OrderReadDto>.Fail("Cart is empty.");

            var order = new Order
            {
                UserId = userId,
                OrderItems = cart.CartItems.Select(ci => new OrderItem
                {
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.Product.Price
                }).ToList()
            };

            order.TotalPrice = order.OrderItems.Sum(oi => oi.UnitPrice * oi.Quantity);

            _unitOfWork.OrderRepository.Insert(order);
            _unitOfWork.CartRepository.Delete(cart);
            await _unitOfWork.SaveChangesAsync();

            return GeneralResult<OrderReadDto>.SuccessResult(MapToOrderReadDto(order));
        }

        public async Task<GeneralResult<IEnumerable<OrderReadDto>>> GetOrdersAsync(string userId)
        {
            var orders = await _unitOfWork.OrderRepository.GetOrdersByUserIdAsync(userId);
            var result = orders.Select(MapToOrderReadDto).ToList();
            return GeneralResult<IEnumerable<OrderReadDto>>.SuccessResult(result);
        }

        public async Task<GeneralResult<OrderReadDto>> GetOrderByIdAsync(string userId, int orderId)
        {
            var order = await _unitOfWork.OrderRepository.GetOrderByIdWithItemsAsync(orderId);
            if (order == null || order.UserId != userId)
                return GeneralResult<OrderReadDto>.NotFound();

            return GeneralResult<OrderReadDto>.SuccessResult(MapToOrderReadDto(order));
        }

        private OrderReadDto MapToOrderReadDto(Order order) => new()
        {
            Id = order.Id,
            TotalPrice = order.TotalPrice,
            CreatedAt = order.CreatedAt,
            Items = order.OrderItems.Select(oi => new OrderItemReadDto
            {
                ProductId = oi.ProductId,
                ProductTitle = oi.Product.Title,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        };
    }
}