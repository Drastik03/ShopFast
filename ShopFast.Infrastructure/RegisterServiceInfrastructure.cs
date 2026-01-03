using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ShopFast.Application.Contracts.Cloud;
using ShopFast.Application.Contracts.Notification;
using ShopFast.Application.Contracts.Service;
using ShopFast.Application.Stripe;
using ShopFast.Infrastructure.Notifications;
using ShopFast.Infrastructure.Services.Cloud;
using ShopFast.Infrastructure.Stripe;
using Stripe;

namespace ShopFast.Infrastructure
{
    public static class RegisterServiceInfrastructure
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<INotificationEmail, NotificationService>();
            services.Configure<CloudinarySettings>(opt =>
            {
                opt.ApiKeyCloud = configuration["CloudinarySettings:ApiKeyCloud"]!;
                opt.CloudName = configuration["CloudinarySettings:CloudName"]!;
                opt.SecretKeyCloud = configuration["CloudinarySettings:SecretKeyCloud"]!;
            });
            services.Configure<StripeModel>(opt =>
            {
                opt.SecretKey = configuration["Stripe:SecretKey"]!;
                opt.PublishableKey = configuration["Stripe:PublishableKey"]!;
                opt.WebhookSecret = configuration["Stripe:SecretkeyWebhook"]!;
            });

            services.AddTransient<ICloud, CloudService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<TokenService>();

            services.AddScoped<CustomerService>();
            services.AddScoped<ChargeService>();
            services.AddScoped<ProductService>();
            services.AddScoped<IProductStockService, ProductStockService>();

            //redis
            services.AddStackExchangeRedisOutputCache(opt =>
            {
                opt.Configuration = configuration.GetConnectionString("Redis");
            });
            return services;
        }
    }
}
