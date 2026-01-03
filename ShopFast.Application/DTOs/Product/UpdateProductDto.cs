using ShopFast.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.DTOs.Product
{
    public class UpdateProductDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal DiscountPrice { get; set; }
        public ProductType ProductType { get; set; }
        public List<CreateProductVariantDTO> Variants { get; set; } = [];
        public List<int> CategoryIds { get; set; } = [];
    }
}
