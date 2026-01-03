using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Persistence.Configurations
{
    public class CategoryProductConfig : IEntityTypeConfiguration<CategoryProduct>
    {
        public void Configure(EntityTypeBuilder<CategoryProduct> builder)
        {
            builder.HasKey(cp => new { cp.CategoryId, cp.ProductId });
            builder.HasOne(cp => cp.Category)
                   .WithMany(c => c.CategoryProducts)
                   .HasForeignKey(cp => cp.CategoryId);
            builder.HasOne(cp => cp.Product)
                   .WithMany(p => p.CategoryProducts)
                   .HasForeignKey(cp => cp.ProductId);
        }
    }
}
