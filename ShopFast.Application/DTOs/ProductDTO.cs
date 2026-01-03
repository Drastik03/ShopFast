using ShopFast.Domain.Enums;

namespace ShopFast.Application.DTOs.Product
{
    /// <summary>
    /// Data Transfer Object for get Product.
    /// </summary>
    public class ProductDTO
    {
        /// <summary>
        /// Gets or sets the unique identifier for the product.
        /// </summary>
        public required Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the title of the product.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the product.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the SKU (Stock Keeping Unit) of the product.
        /// </summary>
        public string Slug { get; set; } = string.Empty;
        /// <summary>
        /// Product is favorite
        /// </summary>
        public bool IsFavourite { get; set; }
        /// <summary>
        /// Gets or sets the price of the product.
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// Discount for product
        /// </summary>
        public decimal DiscountPrice { get; set; }
        /// <summary>
        /// Gets or sets the type of the product.
        /// </summary>
        public ProductType ProductType { get; set; }
        /// <summary>
        /// Variants of product
        /// </summary>
        public List<ProductVariantDTO> Variants { get; set; } = [];
        /// <summary>
        /// Gets or sets the list of category IDs associated with the product.
        /// </summary>
        public List<string> CategoryNames { get; set; } = [];

        /// <summary>
        /// Gets or sets the list of image URLs associated with the product.
        /// </summary>
        public List<string> ImageUrls { get; set; } = [];
    }
}
