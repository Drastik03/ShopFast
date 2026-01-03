using FluentResults;
using MediatR;
using ShopFast.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.AddCart.Request.Query
{
    public class ProductsCartQuery : IRequest<Result<CartDTO>>
    {
    }
}
