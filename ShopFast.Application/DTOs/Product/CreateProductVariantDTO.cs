using ShopFast.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.DTOs.Product
{
    public class CreateProductVariantDTO
    {
        public Guid Id { get; set; }
        //public Color? Color { get; set; }
        public string? ColorName { get; set; }   // "Rojo", "Oro Rosa"
        public string? ColorHex { get; set; }    // "#FFD700"
        public Size? Size { get; set; }
        public int Stock { get; set; }
        public decimal ExtraPrice { get; set; }
        public string? Material { get; set; }
        public decimal? ShoeSize { get; set; }
    }
}
