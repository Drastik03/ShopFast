using FluentResults;
using MediatR;
using ShopFast.Application.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Product.Request.Query
{
    public class GetProductQuery : IRequest<Result<ProductDTO>>
    {
        public string Slug { get; set; }
    }
}
