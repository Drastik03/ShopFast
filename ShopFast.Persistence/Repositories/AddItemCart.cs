using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.DTOs;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Persistence.Repositories
{
    public class AddItemCart : GenericRepository<CartItem>, IAddCartRepository
    {
        private readonly ShopFastDbContext _context;

        public AddItemCart(ShopFastDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task AddToCartAsync(CartItem item)
        {
            await _context.CartItems.AddAsync(item);
        }

        public async Task<CartItem?> GetCartItemAsync(
                long cartId,
                Guid productId,
                Guid variantId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(ci =>
                    ci.CartId == cartId &&
                    ci.ProductId == productId &&
                    ci.VariantId == variantId
                );
        }

        public async Task<IEnumerable<CartItem>> GetCartItemsByUserId(string userId)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                return Task.FromResult<IEnumerable<CartItem>>(new List<CartItem>()).Result;

            var cartItems = await _context.CartItems
                .Where(ci => ci.CartId == cart.Id)
                .Include(ci => ci.Product)               
                    .ThenInclude(p => p.ProductImages) 
                .ToListAsync();
            return cartItems;
        }
        
        //Remover
        public async Task<CartItem> ClearCartAsync(string userId)
        {
            var cartItems = await _context.CartItems
                .Where(ci => ci.Cart!.UserId == userId)
                .ToListAsync();
            if(!cartItems.Any())
            {
                return null;
            }
            _context.CartItems.RemoveRange(cartItems);
            return cartItems.FirstOrDefault();
        }

        public async Task<Unit> RemoveItemToCart(Guid idItem, long cartId)
        {
            var item = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.Id == idItem && ci.CartId == cartId);
            if (item != null)
            {
                _context.CartItems.Remove(item);
            }
            return Unit.Value;
        }
    }

}
