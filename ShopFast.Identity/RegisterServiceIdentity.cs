using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Identity.Models;
using ShopFast.Identity.Seed;
using ShopFast.Identity.Services;
using ShopFast.Identity.Utils;
using System.Text;

namespace ShopFast.Identity
{
    public static class RegisterServiceIdentity
    {
        public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration configuration)
        {
            //DbContext
            services.AddDbContext<ShopFastIdentityDbContext>(opt =>
            {
                opt.UseSqlServer(
                    configuration.GetConnectionString("ShopFastConnectionString"),
                    b => b.MigrationsAssembly(typeof(ShopFastIdentityDbContext).Assembly.FullName)
                    );
            });
            services.AddAuthorization(opt =>
            {
                opt.AddPolicy("Admin", policy => policy.RequireRole("Admin"));  
                opt.AddPolicy("User", policy => policy.RequireRole("User"));

            });


            //Authentication BEARER JWT
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["JwtSettings:Audience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["JwtSettings:SecretKey"]!)
                    )
                };
                opt.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = 401;
                        context.Response.ContentType = "application/json";
                        await context.Response.WriteAsJsonAsync(new
                        {
                            Type = "https://httpstatuses.com/401",
                            Title = "Unauthorized",
                            Status = 401,
                            Detail = "You are not authorized to access this resource.",
                            Instance = context.Request.Path.Value
                        });
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = 403;
                        context.Response.ContentType = "application/json";
                        await context.Response.WriteAsJsonAsync(new
                        {
                            Type = "https://httpstatuses.com/403",
                            Title = "Forbidden",
                            Status = 403,
                            Detail = "You do not have permission to access this resource.",
                            Instance = context.Request.Path.Value
                        });
                    }
                };
            });

            // Configuraciones de identidad y autenticación
            services.AddIdentityCore<User>(opt =>
            {
                //User options
                opt.User.RequireUniqueEmail = true;
                //Password options
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequiredLength = 6;
                opt.Password.RequireDigit = true;
                opt.Password.RequireUppercase = true;
                opt.Password.RequireLowercase = true;
                //SignIn options
                opt.SignIn.RequireConfirmedEmail = false;
                //Lockout options
                opt.Lockout.AllowedForNewUsers = true;
                opt.Lockout.MaxFailedAccessAttempts = 5;
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

            })
                .AddUserManager<UserManager<User>>()
                .AddSignInManager<SignInManager<User>>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ShopFastIdentityDbContext>()
                .AddDefaultTokenProviders();

            //Service
            //services.Configure<DataProtectionTokenProviderOptions>(opt =>
            //{
            //    opt.TokenLifespan = TimeSpan.FromHours(4);
            //});

            services.AddDataProtection();

            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddTransient<IUtilsIdentity, UtilsIdentity>();

            services.AddHttpContextAccessor();

            return services;
        }

        public static async Task SeedIdentityDataAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await UserSeed.SeedUsersAsync(userManager, roleManager);
        }
    }

    public class ShopFastIdentifyDbContextFactory : IDesignTimeDbContextFactory<ShopFastIdentityDbContext>
    {
        public ShopFastIdentityDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ShopFastIdentityDbContext>();
            //Configiguration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            optionsBuilder.UseSqlServer(configuration.GetConnectionString("ShopFastConnectionString"),
                b => b.MigrationsAssembly(typeof(ShopFastIdentityDbContext).Assembly.FullName));

            return new ShopFastIdentityDbContext(optionsBuilder.Options);
        }
    }
}