namespace ShopFast.Api.Extensions
{
    /// <summary>
    /// Extension methods for HttpContext to insert custom headers.
    /// </summary>
    public static class HttpContextExtensions 
    {
        /// <summary>
        /// Inserts a custom header "X-Total-Count" into the HTTP response to indicate the total number of records.
        /// </summary>
        /// <param name="httpContext"></param>
        /// <param name="total"></param>
        public static void InsertTotalRecordInHeader(this HttpContext httpContext, int total)
        {
            httpContext!.Response.Headers.Append("X-Total-Count", total.ToString());
        }
    }
}
