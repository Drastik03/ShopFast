using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.DTOs;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.AddCart.Request.Query;

namespace ShopFast.Application.UseCases.AddCart.Handler.Query
{
    public class ProductsCartHandler
        : IRequestHandler<ProductsCartQuery, Result<CartDTO>>
    {
        private readonly ILogger<ProductsCartHandler> _logger;
        private readonly IAddCartRepository _addCartRepository;
        private readonly IUserService _userService;

        public ProductsCartHandler(
            ILogger<ProductsCartHandler> logger,
            IAddCartRepository addCartRepository,
            IUserService userService)
        {
            _logger = logger;
            _addCartRepository = addCartRepository;
            _userService = userService;
        }

        public async Task<Result<CartDTO>> Handle(
            ProductsCartQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _userService.GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Result.Fail(new UnauthorizeException("User is not authorized"));

            var cartItems = await _addCartRepository
                .GetCartItemsByUserId(userId);

            if (cartItems == null || !cartItems.Any())
            {
                return Result.Ok(new CartDTO
                {
                    Id = 0,
                    Items = new List<CartItemDto>(),
                    TotalPrice = 0
                });
            }

            var cartItemDtos = new List<CartItemDto>();
            decimal totalPrice = 0;

            foreach (var item in cartItems)
            {
                var price = item.Product.Price;
                var discount = item.Product.DiscountPrice;

                decimal finalPrice;

                if (discount > 0 && discount < 1)
                {
                    finalPrice = price - (price * discount);
                }
                else if (discount >= 1 && discount < price)
                {
                    finalPrice = discount;
                }
                else
                {
                    finalPrice = price;
                }

                finalPrice = Math.Round(finalPrice, 2);

                var itemTotal = Math.Round(finalPrice * item.Quantity, 2);

                cartItemDtos.Add(new CartItemDto
                {
                    Id = item.Id,
                    CartId = item.CartId,
                    ProductId = item.ProductId,
                    Title = item.Product.Title,
                    Description = item.Product.Description,
                    ImageUrl = item.Product.ProductImages
                        .Select(i => i.ImageUrl)
                        .FirstOrDefault() ?? string.Empty,
                    Price = price,
                    DiscountPrice = discount,
                    Quantity = item.Quantity,
                    Total = itemTotal
                });

                totalPrice += itemTotal;
            }

            totalPrice = Math.Round(totalPrice, 2);

            var cartDto = new CartDTO
            {
                Id = cartItems.First().CartId,
                Items = cartItemDtos,
                TotalPrice = totalPrice
            };

            return Result.Ok(cartDto);
        }
    }
}
