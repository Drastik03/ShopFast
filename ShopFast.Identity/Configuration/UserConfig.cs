using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopFast.Identity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Identity.Configuration
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.FirstName).IsRequired().HasMaxLength(60);
            builder.Property(u => u.LastName).IsRequired().HasMaxLength(60);
            builder.Property(u => u.DateOfBirth).IsRequired();
            builder.Property(u => u.UserName).HasMaxLength(60);
            builder.Property(u=>u.Email)
                .IsRequired()
                .HasMaxLength(60)
                .HasConversion(v=>v.ToLower(),v=>v);
        }
    }
}
