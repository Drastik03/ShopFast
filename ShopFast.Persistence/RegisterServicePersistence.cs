using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Persistence.Repositories;
using ShopFast.Persistence.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Persistence
{
    public static class RegisterServicePersistence
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ShopFastDbContext>(opt =>
            {
                opt.UseSqlServer(
                    configuration.GetConnectionString("ShopFastConnectionString"),
                    options =>
                    {
                        options.MigrationsAssembly("ShopFast.Persistence");
                        options.MigrationsHistoryTable("__EFMigrationsHistory", "Shop");
                    }
                );


            });

            //REPOSITORIES
            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
            services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductImageRepository, ProductImageRepository>();
            services.AddScoped<IAddCartRepository, AddItemCart>();
            services.AddScoped<ICartRepository, CartRepository>();
            services.AddScoped<IFavoriteRepository, FavoriteRepository>();

            //Servicio unit of work

            return services;

        }
    }
}
