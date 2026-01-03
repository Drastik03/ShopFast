using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Contracts.Repository
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetById(Guid id);
        Task<IEnumerable<T>> GetAll();
        Task<int> TotalRegister();
        Task<T> Save(T entidad);
        Task Update(T entidad);
        Task Delete(T entidad);
    }
}
