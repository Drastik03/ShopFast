using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Contracts.Repository
{
    public interface IFavoriteRepository : IRepository<Favorites>
    {
        Task<List<Favorites>> GetFavoritesByUserId(string userId);
        Task AddFavorite(Favorites favorite);
        Task<Favorites?> GetByUserAndProductAsync(string userId, Guid productId);

    }
}
