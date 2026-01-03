using AutoMapper;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.Favorites.Request.Command;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Favorites.Handler.Command
{
    public class AddFavoriteHandler : IRequestHandler<AddFavoriteCommand, Result<Unit>>
    {
        private readonly IFavoriteRepository _favoriteRepository;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AddFavoriteHandler> _logger;

        public AddFavoriteHandler(IFavoriteRepository favoriteRepository, IMapper mapper, IUnitOfWork unitOfWork, ILogger<AddFavoriteHandler> logger, IUserService userService)
        {
            _favoriteRepository = favoriteRepository;
            _userService = userService;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Result<Unit>> Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
        {
            var favoriteEntity = _mapper.Map<Domain.Entities.Favorites>(request.FavoriteDTO);
            var userId = _userService.GetUserId();
            favoriteEntity.UserId = userId;
            if (userId is null)
            {
                _logger.LogWarning("User ID from token is null or does not match the User ID in FavoriteDTO.");
                return Result.Fail(new BadRequestException(
                    "Invalid request: User ID from token is missing or does not match the User ID in FavoriteDTO.",
                    []
                ));
            }

            await _favoriteRepository.AddFavorite(favoriteEntity);
            await _unitOfWork.Commit();
            _logger.LogInformation("Favorite added successfully: {@Favorite}", favoriteEntity);
            return Result.Ok(Unit.Value);
        }
    }
}
