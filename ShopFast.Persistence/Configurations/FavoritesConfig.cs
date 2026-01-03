using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopFast.Domain.Entities;
using ShopFast.Identity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Persistence.Configurations
{
    public class FavoritesConfig : IEntityTypeConfiguration<Favorites>
    {
        public void Configure(EntityTypeBuilder<Favorites> builder)
        {
            builder.HasKey(f => new { f.ProductId, f.UserId });

            builder.Property(f => f.UserId)
                   .IsRequired();
            builder.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(c => c.UserId)
                   .HasPrincipalKey(u => u.Id)
                   .OnDelete(DeleteBehavior.Cascade)
                   .HasConstraintName("FK_Favorite_AspNetUsers_UserId");

            builder.Property(f=>f.CreatedAt)
                     .IsRequired()
                     .HasDefaultValueSql("GETUTCDATE()");
            builder.HasOne(f => f.Product)
                   .WithMany(p => p.Favorites) 
                   .HasForeignKey(f => f.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
