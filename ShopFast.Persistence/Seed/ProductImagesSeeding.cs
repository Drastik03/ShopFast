using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Persistence.Seed
{
    public class ProductImagesSeeding : IEntityTypeConfiguration<ProductImages>
    {
        public void Configure(EntityTypeBuilder<ProductImages> builder)
        {
            //builder.HasData(
            //    new ProductImages
            //    {
            //        Id = 1,
            //        ProductId = Guid.Parse("a1b2c3d4-e5f6-4789-1234-56789abcdef0"),
            //        ImageUrl = "https://example.com/images/product1_img1.jpg",
            //        ImageOrder = 1
            //    },
            //    new ProductImages
            //    {
            //        Id = 2,
            //        ProductId = Guid.Parse("a1b2c3d4-e5f6-4789-1234-56789abcdef0"),
            //        ImageUrl = "https://example.com/images/product1_img2.jpg",
            //        ImageOrder = 2
            //    },
            //    new ProductImages
            //    {
            //        Id = 3,
            //        ProductId = Guid.Parse("b2c3d4e5-f678-4890-2345-6789abcdef01"),
            //        ImageUrl = "https://example.com/images/product2_img1.jpg",
            //        ImageOrder = 1
            //    },
            //    new ProductImages
            //    {
            //        Id = 4,
            //        ProductId = Guid.Parse("c3d4e5f6-7890-4901-3456-789abcdef012"),
            //        ImageUrl = "https://example.com/images/product3_img1.jpg",
            //        ImageOrder = 1
            //    },
            //    new ProductImages
            //    {
            //        Id = 5,
            //        ProductId = Guid.Parse("d4e5f678-8901-4012-4567-89abcdef0123"),
            //        ImageUrl = "https://example.com/images/product4_img1.jpg",
            //        ImageOrder = 1
            //    }
              
            //);
        }
    }
}
