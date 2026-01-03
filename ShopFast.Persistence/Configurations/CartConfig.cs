using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopFast.Domain.Entities;
using ShopFast.Identity.Models;

namespace ShopFast.Persistence.Configurations
{
    public class CartConfig : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.CreatedAt)
                   .IsRequired();

            builder.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(c => c.UserId)
                   .HasPrincipalKey(u => u.Id)
                   .OnDelete(DeleteBehavior.Cascade)
                   .HasConstraintName("FK_Cart_AspNetUsers_UserId");


        }
    }
}
