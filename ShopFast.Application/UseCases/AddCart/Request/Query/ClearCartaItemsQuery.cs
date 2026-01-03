using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.AddCart.Request.Query
{
    public class ClearCartaItemsQuery : IRequest<Result<Unit>>
    {
        public string UserId { get; set; }
    }
}
