using Microsoft.OpenApi.Models;

namespace ShopFast.Api.Extensions.Swagger
{
    /// <summary>
    /// Extension methods for configuring Swagger services.
    /// </summary>
    public static class SwaggerExtension
    {
        /// <summary>
        /// Adds and configures Swagger generation services.
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddSwaggerGenService(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SupportNonNullableReferenceTypes();
                options.UseInlineDefinitionsForEnums();
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "ShopFast API Documentation",
                    Description = "API documentation for ShopFast application",
                    Version = "v1",
                    Contact = new OpenApiContact
                    {
                        Name = "ShopFast Support",
                        Email = "shopfast03@gmail.com",
                        Url = new Uri("https://shopfast.com/support")
                    },
                    License = new OpenApiLicense
                    {
                        Name = "ShopFast-License",
                        Url = new Uri("https://opensource.org/licenses/MIT"),
                    },
                    TermsOfService = new Uri("https://shopfast.com/terms"),
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme.",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    },
                });


               options.OperationFilter<FilterAuthorizationSwagger>();


                var xmlFiles = Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.AllDirectories);
                foreach (var xmlFile in xmlFiles)
                {
                    options.IncludeXmlComments(xmlFile, includeControllerXmlComments: true);
                }
            });

            return services;
        }
    }
}
