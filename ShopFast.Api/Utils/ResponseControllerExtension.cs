using FluentResults.Extensions.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace ShopFast.Api.Utils
{
    /// <summary>
    /// Custom Response Controller Extension to handle FluentResults in ASP.NET Core Controllers.
    /// </summary>
    public class ResponseControllerExtension : DefaultAspNetCoreResultEndpointProfile
    {
        private readonly IHttpContextAccessor _httpContextAccessor = new HttpContextAccessor();
        /// <summary>
        /// Constructor
        /// </summary>
        public ResponseControllerExtension()
        {
            
        }
        /// <summary>
        /// Transform result to ActionResult.
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public override ActionResult TransformFailedResultToActionResult(FailedResultToActionResultTransformationContext context)
        {
            var instnce = _httpContextAccessor.HttpContext!.Request.Path;
            var firstError = context.Result.Errors.FirstOrDefault();

            if (firstError != null && firstError.Metadata.TryGetValue("StatusCode", out var statusCodeString))
            {
                var statusCode = Convert.ToInt16(statusCodeString);
                var problemDetails = new ProblemDetails
                {
                    Type = $"https://httpstatuses.com/{statusCode}",
                    Title = firstError.Message,
                    Status = statusCode,
                    Detail = firstError.Message,
                    Instance = instnce
                };
                if(statusCode == 400)
                {
                    foreach(var error in context.Result.Errors)
                    {
                        if(error.Metadata.TryGetValue("Errors", out var errorsObj) && errorsObj is IEnumerable<string> errors)
                        {
                            problemDetails.Extensions["errors"] = errors;

                        }
                    }
                }              
                return new ObjectResult(problemDetails)
                {
                    StatusCode = statusCode,
                };
            }
            return base.TransformFailedResultToActionResult(context);
        }
    }
}
