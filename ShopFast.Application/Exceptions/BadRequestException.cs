using FluentResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Exceptions
{
    public class BadRequestException : Error
    {
        public BadRequestException(string message, IEnumerable<string>? errors) : base(message)
        {
            Metadata.Add("StatusCode", 400);
            Metadata.Add("Errors", errors?.ToList());
        }
    }
}
