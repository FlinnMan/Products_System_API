namespace ProductsSystem.BLL
{
    public class CartReadDto
    {
        public int Id { get; set; }
        public List<CartItemReadDto> Items { get; set; } = new();
        public decimal Total { get; set; }
    }

    public class CartItemReadDto
    {
        public int ProductId { get; set; }
        public string ProductTitle { get; set; } = string.Empty;
        public string? ProductImageUrl { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal => UnitPrice * Quantity;
    }
}