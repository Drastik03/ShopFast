using AutoMapper;
using MediatR;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.DTOs.Product;
using ShopFast.Application.UseCases.Product.Request.Query;
using ShopFast.Application.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Product.Handler.Query
{
    public class GetProductsHandler : IRequestHandler<GetProductsQuery, PaginationDTO<ProductDTO>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public GetProductsHandler(IProductRepository productRepository, IMapper mapper, IUserService userService)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _userService = userService;
        }

        public async Task<PaginationDTO<ProductDTO>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var user = _userService.GetUserId();
            var filters = await _productRepository.GetFilters(request.FilterProduct); 


            var total = filters.Count();
            var page = request.FilterProduct.Page;
            var size = request.FilterProduct.Size;
            var productDTOs = _mapper.Map<IEnumerable<ProductDTO>>(filters);

            return new PaginationDTO<ProductDTO>
            {
                Total = total,
                Page = page,
                Size = size,
                Elements = productDTOs.ToList()
            };
        }
    }
}
