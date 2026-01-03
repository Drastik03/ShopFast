using FluentResults;
using MediatR;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.Favorites.Handler.Command;
using System.Net;

namespace ShopFast.Application.UseCases.Favorites.Handler.Query
{
    public class DeleFavoriteProductHandler
        : IRequestHandler<DeleteFavoriteProductCommand, Result<Unit>>
    {
        private readonly IFavoriteRepository _favoriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _usserService;

        public DeleFavoriteProductHandler(
            IFavoriteRepository favoriteRepository,
            IUnitOfWork unitOfWork,
            IUserService usserService
            )
        {
            _favoriteRepository = favoriteRepository;
            _unitOfWork = unitOfWork;
            _usserService = usserService;
        }

        public async Task<Result<Unit>> Handle(
                DeleteFavoriteProductCommand request,
                CancellationToken cancellationToken)
        {
            string userId = _usserService.GetUserId();

            var favorite = await _favoriteRepository
                .GetByUserAndProductAsync(userId, request.ProductId);

            if (favorite == null)
            {
                return Result.Fail(
                    new NotFoundException(
                        "No se pudo quitar de favoritos",
                        HttpStatusCode.NotFound
                    )
                );
            }

            await _favoriteRepository.Delete(favorite);
            await _unitOfWork.Commit();

            return Result.Ok(Unit.Value);
        }

    }
}
