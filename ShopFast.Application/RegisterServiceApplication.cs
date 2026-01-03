using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Mappers;
using ShopFast.Application.Validations;

namespace ShopFast.Application
{
    public static class RegisterServiceApplication
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Add AutoMapper
            services.AddAutoMapper(opt =>
            {
                opt.LicenseKey = configuration["LuckyPennyKey"];
            }, typeof(RegisterServiceApplication).Assembly);

            // Add FluentValidation / MediatR
            services.AddMediatR(opt =>
            {
                opt.LicenseKey = configuration["LuckyPennyKey"];
                opt.RegisterServicesFromAssembly(typeof(RegisterServiceApplication).Assembly);
            });

            services.AddTransient<IValidator, ProductValidator>();
            services.AddTransient<IValidator, UserCreateValidator>();

            return services;
        }
    }
}
