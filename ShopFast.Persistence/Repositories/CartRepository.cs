using ShopFast.Application.Contracts.Repository;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Persistence.Repositories
{
    public class CartRepository : GenericRepository<Cart>, ICartRepository
    {
        private readonly ShopFastDbContext _context;
        public CartRepository(ShopFastDbContext context) : base(context)
        {
            _context = context;
        }

        public Task Delete(Cart entidad)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Cart>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<Cart?> GetById(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<Cart> GetCartByUserIdAsync(string userId)
        {
            var existCart = _context.Carts.FirstOrDefault(c => c.UserId == userId);
            if (existCart==null)
            {
                return Task.FromResult<Cart>(null!);
            }
            return Task.FromResult(existCart);
        }

        public Task<Cart> GetCartId(string user)
        {
            var cart = _context.Carts.FirstOrDefault(c => c.UserId == user);
            if (cart == null)
            {
                return Task.FromResult<Cart>(null!);
            }
            return Task.FromResult(cart);
        }

        public Task<Cart> Save(Cart entidad)
        {
            _context.Carts.Add(entidad);
            return Task.FromResult(entidad);
        }

        public Task<int> TotalRegister()
        {
            throw new NotImplementedException();
        }

        public Task Update(Cart entidad)
        {
            throw new NotImplementedException();
        }
        public Task UpdateCartItemAsync(CartItem existingItem)
        {
            _context.CartItems.Update(existingItem);
            return Task.CompletedTask;
        }
    }
}
