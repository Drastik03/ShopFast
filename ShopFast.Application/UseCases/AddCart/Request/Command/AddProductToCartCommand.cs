using FluentResults;
using MediatR;
using ShopFast.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.AddCart.Request.Command
{
    public class AddProductToCartCommand : IRequest<Result<Unit>>
    {
        public AddCartDto AddCartDto { get; set; } = null!;
    }
}
