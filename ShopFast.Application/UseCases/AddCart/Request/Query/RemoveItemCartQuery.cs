using FluentResults;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.AddCart.Request.Query
{
    public class RemoveItemCartQuery : IRequest<Result<Unit>>
    {
        public long CartId { get; set; }
        public Guid CartItemId { get; set; }
    }
}
