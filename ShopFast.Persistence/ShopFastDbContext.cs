using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Domain.Commons;
using ShopFast.Domain.Entities;
using ShopFast.Identity;
using ShopFast.Identity.Models;

namespace ShopFast.Persistence
{
    public class ShopFastDbContext : DbContext
    {
        private readonly IUserService _userService;
        public ShopFastDbContext(DbContextOptions<ShopFastDbContext> options, IUserService userService) : base(options)
        {
            _userService = userService;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Ignore<User>();

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>(b =>
            {
                b.ToTable("AspNetUsers", t => t.ExcludeFromMigrations());
                b.HasKey(u => u.Id);
            });


            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopFastDbContext).Assembly);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(w=>w.Ignore(RelationalEventId.PendingModelChangesWarning));

        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach(var entry in ChangeTracker.Entries())
            {
                if(entry.Entity is BaseEntity trackable)
                {
                    switch (entry.State)
                    {
                        case EntityState.Added:
                            trackable.CreatedAt = DateTime.UtcNow;
                            trackable.CreatedBy = _userService.GetUserId();
                            break;
                        case EntityState.Modified:
                            trackable.LastModifiedAt = DateTime.UtcNow;
                            trackable.LastModifiedBy = _userService.GetUserId();
                            break;
                    }

                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        public DbSet<Product> Product { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<ProductImages> ProductImages { get; set; }
        public DbSet<ProductVariant> ProductVariant { get; set; }
        public DbSet<CategoryProduct> CategoryProduct { get; set; }
        public DbSet<Favorites> Favorites { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        }
}
