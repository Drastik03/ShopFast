using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Domain.Entities
{
    public class ProductVariant
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        //public string? Color { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public string? ColorHex { get; set; }
        public string? Size { get; set; } = string.Empty;
        public int Stock { get; set; }
        public decimal ExtraPrice { get; set; }
        public decimal? ShoeSize { get; set; }
        public string? Material { get; set; } = string.Empty;
        // Navigation Property
        public Product Product { get; set; } = null!;

    }
}
