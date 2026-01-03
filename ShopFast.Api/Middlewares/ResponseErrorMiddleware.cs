using FluentResults;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace ShopFast.Api.Middlewares
{
    /// <summary>
    /// Middleware to handle unhandled exceptions and return a standardized error response.
    /// </summary>
    public class ResponseErrorMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ResponseErrorMiddleware> _logger;
        /// <summary>
        /// Constructor for ResponseErrorMiddleware.
        /// </summary>
        /// <param name="next"></param>
        /// <param name="logger"></param>
        public ResponseErrorMiddleware(RequestDelegate next, ILogger<ResponseErrorMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        /// <summary>
        /// InvokeAsync method to process HTTP requests and handle exceptions.
        /// </summary>
        /// <param name="httpContext"></param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext); 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");

                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                httpContext.Response.ContentType = "application/json";
               
               
                var problemDetails = new ProblemDetails
                {
                    Type = "https://httpstatuses.com/500",
                    Title = "Internal Server Error",
                    Status = 500,
                    Detail = ex.Message,
                    Instance = httpContext.Request.Path
                };

                var json = JsonSerializer.Serialize(problemDetails);
                await httpContext.Response.WriteAsync(json);
            }
        }
    }
    /// <summary>
    /// Extension method to add the ResponseErrorMiddleware to the ASP.NET Core pipeline.
    /// </summary>
    public static class ResponseErrorMiddlewareExtensions
    {
        /// <summary>
        /// Adds the ResponseErrorMiddleware to the application's request pipeline.
        /// </summary>
        /// <param name="builder"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseResponseErrorMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ResponseErrorMiddleware>();
        }
    }
}