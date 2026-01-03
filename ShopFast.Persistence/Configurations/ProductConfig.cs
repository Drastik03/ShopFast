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
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Description).HasMaxLength(1000);
            builder.Property(x => x.Slug).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Price)
                   .HasPrecision(5, 2);
            builder.Property(x => x.ProductType)
                   .IsRequired()
                   .HasConversion<int>();
            //builder.Property(x=> x.Stock).HasDefaultValue(0);
            builder.Property(x => x.IsAvailable).HasDefaultValue(true);
            builder.HasIndex(x => x.Slug);
            builder.HasIndex(x => x.Title);
        }
    }
}