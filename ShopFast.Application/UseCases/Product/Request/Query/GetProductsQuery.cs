using MediatR;
using ShopFast.Application.DTOs.Product;
using ShopFast.Application.Filters;
using ShopFast.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Product.Request.Query
{
    public class GetProductsQuery : IRequest<PaginationDTO<ProductDTO>>
    {
        public FilterProduct FilterProduct { get; set; }
    }
}
