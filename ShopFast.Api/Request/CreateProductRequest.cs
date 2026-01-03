using ShopFast.Application.DTOs.Product;

namespace ShopFast.Api.Request
{
    /// <summary>
    /// Request para crear un producto. 
    /// </summary>
    public class CreateProductRequest
    {
        /// <summary>
        /// Título del producto.
        /// </summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>
        /// Descripción del producto.
        /// </summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>
        /// Slug del producto (URL amigable).
        /// </summary>
        public string Slug { get; set; } = string.Empty;
        /// <summary>
        /// Precio del producto.
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// IDs de las categorías a las que pertenece el producto.
        /// </summary>
        public List<int> CategoryIds { get; set; } = [];
        /// <summary>
        /// Imágenes del producto.
        /// </summary>
        public List<IFormFile> Images { get; set; } = [];
        /// <summary>
        /// Variantes del producto (por ejemplo, diferentes colores o tamaños).
        /// </summary>
        public List<CreateProductVariantDTO> Variants { get; set; } = [];
    }
}
