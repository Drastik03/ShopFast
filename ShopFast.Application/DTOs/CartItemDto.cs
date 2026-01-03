using ShopFast.Application.DTOs.Product;

namespace ShopFast.Application.DTOs
{
    public class CartItemDto
    {
        public Guid Id { get; set; }
        public long CartId { get; set; }
        public Guid ProductId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal DiscountPrice { get; set; }

        public int Quantity { get; set; }
        public decimal Total { get; set; }

    }
}