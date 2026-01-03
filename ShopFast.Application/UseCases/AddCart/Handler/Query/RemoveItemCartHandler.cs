using FluentResults;
using MediatR;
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
    public class RemoveItemCartHandler : IRequestHandler<RemoveItemCartQuery, Result<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAddCartRepository _addCartRepository;

        public RemoveItemCartHandler(IUnitOfWork unitOfWork, IAddCartRepository addCartRepository)
        {
            _unitOfWork = unitOfWork;
            _addCartRepository = addCartRepository;
        }

        public async Task<Result<Unit>> Handle(RemoveItemCartQuery request, CancellationToken cancellationToken)
        {
           var removeItem = await _addCartRepository.RemoveItemToCart(request.CartItemId, request.CartId);
           if (removeItem.ToResult().IsFailed)
           {
                return Result.Fail(new NotFoundException($"No se pudo remover el item del carrito", HttpStatusCode.NotFound));
            }
           await _unitOfWork.Commit();
           return Result.Ok(Unit.Value);
        }
    }
}
