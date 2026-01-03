using Microsoft.EntityFrameworkCore;
using ShopFast.Application.Contracts.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Persistence.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly ShopFastDbContext _context;

        public GenericRepository(ShopFastDbContext context)
        {
            _context = context;
        }

        public Task Delete(T entidad)
        {
            _context.Set<T>().Remove(entidad);
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task<T?> GetById(Guid id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public Task<T> Save(T entidad)
        {
            _context.Set<T>().Add(entidad);
            return Task.FromResult(entidad);
        }

        public async Task<int> TotalRegister()
        {
            return await _context.Set<T>().CountAsync();
        }

        public Task Update(T entidad)
        {
            _context.Set<T>().Update(entidad);
            return Task.CompletedTask;
        }
    }
}
