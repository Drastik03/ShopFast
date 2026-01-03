using MediatR;
using ShopFast.Application.DTOs;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Contracts.Repository
{
    public interface IAddCartRepository : IRepository<CartItem>
    {
        Task<IEnumerable<CartItem>> GetCartItemsByUserId(string userId);
        Task AddToCartAsync(CartItem item);
        Task<CartItem?> GetCartItemAsync(long cartId, Guid productId, Guid variantId);
        Task<CartItem?> ClearCartAsync(string userId);
        Task<Unit> RemoveItemToCart(Guid idItem,long cartId);
    }
}
