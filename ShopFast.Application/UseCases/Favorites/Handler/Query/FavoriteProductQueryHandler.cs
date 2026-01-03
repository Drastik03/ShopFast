using FluentResults;
using MediatR;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.DTOs.Favorites;
using ShopFast.Application.UseCases.Favorites.Request.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Favorites.Handler.Query
{
    public class FavoriteProductQueryHandler : IRequestHandler<FavoriteProductQuery, Result<List<FavoriteDto>>>
    {
        private readonly IUserService _userService;
        private readonly IFavoriteRepository favoriteRepository;

        public FavoriteProductQueryHandler(IUserService userService, IFavoriteRepository favoriteRepository)
        {
            _userService = userService;
            this.favoriteRepository = favoriteRepository;
        }

        public async Task<Result<List<FavoriteDto>>> Handle(
         FavoriteProductQuery request,
         CancellationToken cancellationToken)
            {
                var userId = _userService.GetUserId();

                var favorites = await favoriteRepository.GetFavoritesByUserId(userId);

                var result = favorites.Select(f => new FavoriteDto
                {
                    ProductId = f.ProductId,
                    ProductName = f.Product.Title,
                    ProductPrice = f.Product.Price,
                    ProductImageUrl = f.Product.ProductImages
                        .Select(pi => pi.ImageUrl)
                        .FirstOrDefault() ?? string.Empty
                }).ToList();

                return Result.Ok(result);
            }


    }
}
