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
    public class CategorySeed : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasData(
                new Category
                {
                    Id = 1,
                    Name = "Hombre",
                    CreatedBy = "6a5e2228-c8a0-4fc2-a7e9-4a7c3eeafbf1",
                },
                new Category
                {
                    Id = 2,
                    Name = "Mujer",
                    CreatedBy = "6a5e2228-c8a0-4fc2-a7e9-4a7c3eeafbf1",
                },
                new Category
                {
                    Id = 3,
                    Name = "Niños",
                    CreatedBy = "6a5e2228-c8a0-4fc2-a7e9-4a7c3eeafbf1",
                },
                new Category
                {
                    Id = 4,
                    Name = "Unisex",
                    CreatedBy = "6a5e2228-c8a0-4fc2-a7e9-4a7c3eeafbf1",
                },
                new Category
                {
                    Id = 5,
                    Name = "Calzado",
                    CreatedBy = "6a5e2228-c8a0-4fc2-a7e9-4a7c3eeafbf1",
                },
                new Category
                {
                    Id = 6,
                    Name = "Accesorios",
                    CreatedBy = "6a5e2228-c8a0-4fc2-a7e9-4a7c3eeafbf1",
                }
            );
        }
    }
}