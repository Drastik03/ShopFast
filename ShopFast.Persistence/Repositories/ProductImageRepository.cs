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
    public class ProductImageRepository : GenericRepository<ProductImages>, IProductImageRepository
    {
        private readonly ShopFastDbContext _context;

        public ProductImageRepository(ShopFastDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public Task SaveRange(IEnumerable<ProductImages> entities)
        {
            _context.ProductImages.AddRange(entities);
            return Task.CompletedTask;
        }
    }
}
