namespace ShopFast.Application.DTOs.Product
{
    public class ProductVariantDTO
    {
        public required Guid Id { get; set; }
        public string ColorName { get; set; } = "Default";
        public string? ColorHex { get; set; }
        public string Size { get; set; } = string.Empty;
        public int Stock { get; set; }
        public String Material { get; set; } = string.Empty;
        public decimal ShoeSize { get; set; }
        public decimal ExtraPrice { get; set; }
    }
}