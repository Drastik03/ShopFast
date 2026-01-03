using ShopFast.Domain.Commons;
using ShopFast.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Domain.Entities
{
    public class Product : BaseEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal DiscountPrice { get; set; }
        public bool IsAvailable { get; set; } = true;
        public ProductType ProductType { get; set; }

        //Navigation Property
        public List<CategoryProduct> CategoryProducts { get; set; } = [];
        public List<CartItem> CartItems { get; set; } = [];
        public List<Favorites> Favorites { get; set; } = [];
        public List<ProductImages> ProductImages { get; set; } = [];
        public List<ProductVariant> ProductVariants { get; set; } = [];
    }
}
