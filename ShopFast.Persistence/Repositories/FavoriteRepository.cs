using Microsoft.EntityFrameworkCore;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Persistence.Repositories
{
    public class FavoriteRepository : GenericRepository<Favorites>, IFavoriteRepository
    {
        private readonly ShopFastDbContext _context;
        public FavoriteRepository(ShopFastDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public Task AddFavorite(Favorites favorite)
        {
            _context.Favorites.Add(favorite);
            return Task.CompletedTask;
        }

        public async Task<Favorites?> GetByUserAndProductAsync(
         string userId,
         Guid productId)
        {
            return await _context.Favorites
                .FirstOrDefaultAsync(f =>
                    f.UserId == userId &&
                    f.ProductId == productId);
        }


        public async Task<List<Favorites>> GetFavoritesByUserId(string userId)
        {
            return await _context.Favorites
                .Include(f => f.Product.ProductImages)
                .Include(f => f.Product)
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }

    }
}
