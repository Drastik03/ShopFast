using FluentResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Exceptions
{
    public class UnauthorizeException : Error
    {
        public UnauthorizeException(string message) : base(message)
        {
            Metadata.Add("StatusCode", 401);
        }
    }
}
