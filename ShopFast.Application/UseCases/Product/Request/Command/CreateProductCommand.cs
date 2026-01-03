using FluentResults;
using MediatR;
using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Product.Request.Command
{
    public class CreateProductCommand : IRequest<Result<ProductDTO>>
    {
        public CreateProductDTO CreateProductDTO { get; set; } = null!;
    }

}
