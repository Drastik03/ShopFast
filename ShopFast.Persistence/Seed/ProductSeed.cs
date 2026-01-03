using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopFast.Domain.Entities;

namespace ShopFast.Persistence.Seed
{
    public class ProductSeed : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasData(
                //new Product
                //{
                //    Id = Guid.Parse("d1f2e3c4-a5b6-4789-9012-abcdef123456"),
                //    Title = "Camiseta Básica",
                //    Description = "Camiseta de algodón 100% en color blanco, ideal para uso diario.",
                //    Slug = "camiseta-basica-hombre",
                //    Price = 14.99m,
                //    IsAvailable = true
                //},
                //new Product
                //{
                //    Id = Guid.Parse("f3a4b5c6-c7d8-4901-1234-cdefab987654"),
                //    Title = "Vestido Casual",
                //    Description = "Vestido corto de verano con estampado floral.",
                //    Slug = "vestido-casual-mujer",
                //    Price = 29.99m,
                //    IsAvailable = true
                //},
                //new Product
                //{
                //    Id = Guid.Parse("c3d4e5f6-7890-4901-3456-789abcdef012"),
                //    Title = "Zapatillas Deportivas",
                //    Description = "Zapatillas ligeras para correr, con suela antideslizante.",
                //    Slug = "zapatillas-deportivas",
                //    Price = 49.99m,
                //    IsAvailable = true
                //},
                //new Product
                //{
                //    Id = Guid.Parse("d4e5f678-8901-4012-4567-89abcdef0123"),
                //    Title = "Chaqueta Impermeable",
                //    Description = "Chaqueta resistente al agua, perfecta para días lluviosos.",
                //    Slug = "chaqueta-impermeable-hombre",
                //    Price = 59.99m,
                //    IsAvailable = false
                //},
                //new Product
                //{
                //    Id = Guid.Parse("a4b5c6d7-d8e9-4012-2345-defabc876543"),
                //    Title = "Camiseta Divertida",
                //    Description = "Camiseta con estampado de superhéroes, ideal para niños.",
                //    Slug = "camiseta-divertida-nino",
                //    Price = 12.99m,
                //    IsAvailable = true
                //},
                //new Product
                //{
                //    Id = Guid.Parse("b5c6d7e8-e9f0-4123-3456-efabcd765432"),
                //    Title = "Gorra de Béisbol",
                //    Description = "Gorra ajustable con logo bordado, adecuada para todos.",
                //    Slug = "gorra-beisbol-unisex",
                //    Price = 9.99m,
                //    IsAvailable = true
                //},
                //new Product
                //{
                //    Id = Guid.Parse("e2f3d4c5-b6a7-4890-0123-bcdefa654321"),
                //    Title = "Bolso de Mano",
                //    Description = "Bolso elegante de cuero sintético, perfecto para ocasiones especiales.",
                //    Slug = "bolso-de-mano-mujer",
                //    Price = 39.99m,
                //    IsAvailable = true
                //},
                //new Product
                //{
                //    Id = Guid.Parse("f6e5d4c3-a1b2-3210-5432-abcdef987654"),
                //    Title = "Reloj Deportivo",
                //    Description = "Reloj resistente al agua con cronómetro y monitor de ritmo cardíaco.",
                //    Slug = "reloj-deportivo",
                //    Price = 79.99m,
                //    IsAvailable = true
                //}
            );
        }
    }
}