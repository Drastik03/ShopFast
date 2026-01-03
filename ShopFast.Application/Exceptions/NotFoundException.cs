using FluentResults;
using System.Net;


namespace ShopFast.Application.Exceptions
{
    public class NotFoundException : Error
    {
        public NotFoundException(string message, HttpStatusCode status) : base(message)
        {
            Metadata.Add("StatusCode", ((int)status).ToString());
        }
    }
}
