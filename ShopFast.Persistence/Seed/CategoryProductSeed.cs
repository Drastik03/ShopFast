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
    public class CategoryProductSeed : IEntityTypeConfiguration<CategoryProduct>
    {
        public void Configure(EntityTypeBuilder<CategoryProduct> builder)
        {
            //builder.HasData(
            //    new CategoryProduct
            //    {
            //        CategoryId = 1,
            //        ProductId = Guid.Parse("D1F2E3C4-A5B6-4789-9012-ABCDEF123456")
            //    },
            //    new CategoryProduct
            //    {
            //        CategoryId = 6,
            //        ProductId = Guid.Parse("F6E5D4C3-A1B2-3210-5432-ABCDEF987654")
            //    },
            //    new CategoryProduct
            //    {
            //        CategoryId = 2,
            //        ProductId = Guid.Parse("E2F3D4C5-B6A7-4890-0123-BCDEFA654321")
            //    },
            //    new CategoryProduct
            //    {
            //        CategoryId = 2,
            //        ProductId = Guid.Parse("F3A4B5C6-C7D8-4901-1234-CDEFAB987654")
            //    },
            //    new CategoryProduct
            //    {
            //        CategoryId = 3,
            //        ProductId = Guid.Parse("A4B5C6D7-D8E9-4012-2345-DEFABC876543")
            //    },
             
            //    new CategoryProduct
            //    {
            //        CategoryId = 4,
            //        ProductId = Guid.Parse("B5C6D7E8-E9F0-4123-3456-EFABCD765432")
            //    }
            //);
        }
    }
}
