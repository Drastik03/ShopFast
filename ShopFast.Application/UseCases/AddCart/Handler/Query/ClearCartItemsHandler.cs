using FluentResults;
using MediatR;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.AddCart.Request.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.AddCart.Handler.Query
{
    public class ClearCartItemsHandler : IRequestHandler<ClearCartaItemsQuery, Result<Unit>>
    {
        private readonly IAddCartRepository _addCartRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserService _userService;

        public ClearCartItemsHandler(IAddCartRepository addCartRepository, ICartRepository cartRepository, IUnitOfWork unitOfWork, IUserService userService)
        {
            _addCartRepository = addCartRepository;
            _cartRepository = cartRepository;
            _unitOfWork = unitOfWork;
            _userService = userService;
        }

        public async Task<Result<Unit>> Handle(ClearCartaItemsQuery request, CancellationToken cancellationToken)
        {
            string userId = _userService.GetUserId();
            if (userId == null)
            {
                return Result.Fail(new UnauthorizeException("User is not authorized"));
            }
            var cartItem = await _addCartRepository.ClearCartAsync(userId);
            if(cartItem == null)
            {
                return Result.Fail(new NotFoundException("Cart is already empty",HttpStatusCode.NotFound));
            }
            await _unitOfWork.Commit();
            return Result.Ok(Unit.Value);
        }
    }
}
