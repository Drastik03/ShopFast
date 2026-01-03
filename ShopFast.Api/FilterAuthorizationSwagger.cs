using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ShopFast.Api
{
    /// <summary>
    /// Operation filter to add security requirements to Swagger documentation for endpoints that require authorization.
    /// </summary>
    public class FilterAuthorizationSwagger : IOperationFilter
    {
        /// <summary>
        /// Applies the filter to the given operation.
        /// </summary>
        /// <param name="operation"></param>
        /// <param name="context"></param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var requiresAuth = context.ApiDescription.ActionDescriptor
                .EndpointMetadata.OfType<AuthorizeAttribute>()
                .Any();

            if (!requiresAuth)
                return;

            var allowAnonymous = context.ApiDescription.ActionDescriptor
                .EndpointMetadata.OfType<AllowAnonymousAttribute>()
                .Any();

            if (allowAnonymous)
                return;

            operation.Security = new List<OpenApiSecurityRequirement>
            {
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                }
            };
        }
    }
}
