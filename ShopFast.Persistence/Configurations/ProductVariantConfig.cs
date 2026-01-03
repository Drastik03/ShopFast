using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopFast.Domain.Entities;
using System.Globalization;

namespace ShopFast.Persistence.Configurations
{
    public class ProductVariantConfig : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Product)
                .WithMany(p => p.ProductVariants)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // 🎨 COLOR
            builder.Property(x => x.ColorName)
                .HasMaxLength(50)
                .IsRequired()
                .HasConversion(
                    v => v.ToLower(),
                    v => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(v)
                );

            builder.Property(x => x.ColorHex)
                .HasMaxLength(7)
                .IsRequired(false);

            // 👕 SIZE (ropa)
            builder.Property(x => x.Size)
                .HasMaxLength(10)
                .IsRequired(false)
                .HasConversion(
                    v => v == null ? null : v.ToUpper(),
                    v => v == null ? null : v.ToUpper()
                );

            // 👟 SHOE SIZE (zapatos)
            builder.Property(x => x.ShoeSize)
                .HasPrecision(4, 1)
                .IsRequired(false);

            // 📦 STOCK / PRECIO
            builder.Property(x => x.Stock)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(x => x.ExtraPrice)
                .HasPrecision(8, 2)
                .HasDefaultValue(0m);

            // 🧵 MATERIAL (accesorios / opcional)
            builder.Property(x => x.Material)
                .HasMaxLength(100)
                .IsRequired(false);

            // =========================
            // ✅ ÍNDICES ÚNICOS CORRECTOS
            // =========================

            // 👕 ROPA
            builder.HasIndex(x => new { x.ProductId, x.ColorName, x.Size })
                .IsUnique()
                .HasFilter("[Size] IS NOT NULL AND [ShoeSize] IS NULL");

            // 👟 ZAPATOS
            builder.HasIndex(x => new { x.ProductId, x.ColorName, x.ShoeSize })
                .IsUnique()
                .HasFilter("[ShoeSize] IS NOT NULL AND [Size] IS NULL");

            // 👜 ACCESORIOS
            builder.HasIndex(x => new { x.ProductId, x.ColorName })
                .IsUnique()
                .HasFilter("[Size] IS NULL AND [ShoeSize] IS NULL");
        }
    }
}
