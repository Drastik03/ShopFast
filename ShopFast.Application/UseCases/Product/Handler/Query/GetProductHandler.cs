using AutoMapper;
using FluentResults;
using MediatR;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.DTOs.Product;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.Product.Request.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Product.Handler.Query
{
    public class GetProductHandler : IRequestHandler<GetProductQuery, Result<ProductDTO>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public GetProductHandler(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<Result<ProductDTO>> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetProductWithIncludesBySlug(request.Slug);
            if(product is null)
            {
                return Result.Fail(new NotFoundException($"Product with id {request.Slug} not found.", HttpStatusCode.NotFound));
            }
            var productDTO = _mapper.Map<ProductDTO>(product);
            return Result.Ok(productDTO);
        }
    }
}
