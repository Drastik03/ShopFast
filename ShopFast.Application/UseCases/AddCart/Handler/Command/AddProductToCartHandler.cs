using AutoMapper;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.AddCart.Request.Command;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.AddCart.Handler.Command
{
    public class AddProductToCartHandler : IRequestHandler<AddProductToCartCommand, Result<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICartRepository _cartRepository;
        private readonly IAddCartRepository _addCartRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<AddProductToCartHandler> _logger;
        private readonly IUserService _userService;

        public AddProductToCartHandler(IUnitOfWork unitOfWork, ICartRepository cartRepository, IAddCartRepository addCartRepository, 
            IProductRepository productRepository, IMapper mapper, ILogger<AddProductToCartHandler> logger, IUserService userService)
        {
            _unitOfWork = unitOfWork;
            _cartRepository = cartRepository;
            _addCartRepository = addCartRepository;
            _productRepository = productRepository;
            _mapper = mapper;
            _logger = logger;
            _userService = userService;
        }

        public async Task<Result<Unit>> Handle(
             AddProductToCartCommand request,
             CancellationToken cancellationToken)
        {
            var userId = _userService.GetUserId();

            if (string.IsNullOrEmpty(userId))
                return Result.Fail(new UnauthorizeException("User not authenticated"));

            var cart = await _cartRepository.GetCartByUserIdAsync(userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };

                await _cartRepository.Save(cart);
                await _unitOfWork.Commit();
            }

            var product = await _productRepository.GetByIdWithVariants(request.AddCartDto.ProductId);

            if (product == null)
                return Result.Fail(new NotFoundException("Product not found", HttpStatusCode.NotFound));


            var variant = product.ProductVariants
                .FirstOrDefault(v => v.Id == request.AddCartDto.VariantId);

            if (variant == null)
                return Result.Fail(new NotFoundException("Product variant not found", HttpStatusCode.NotFound));

            var quantityToAdd = request.AddCartDto.Quantity > 0
                ? request.AddCartDto.Quantity
                : 1;

            var existingItem = await _addCartRepository.GetCartItemAsync(
                cart.Id,
                product.Id,
                variant.Id
            );

            var totalQuantity = existingItem != null
                ? existingItem.Quantity + quantityToAdd
                : quantityToAdd;

            if (variant.Stock < totalQuantity)
                return Result.Fail(new BadRequestException($"Not enough stock. Available: {variant.Stock}", []));
            if (existingItem != null)
            {
                existingItem.Quantity = totalQuantity;
                await _cartRepository.UpdateCartItemAsync(existingItem);
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = product.Id,
                    VariantId = variant.Id,
                    Quantity = quantityToAdd
                };

                await _addCartRepository.AddToCartAsync(cartItem);
            }

            await _unitOfWork.Commit();
            return Result.Ok(Unit.Value);
        }


    }
}
