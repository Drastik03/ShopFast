using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Contracts.Repository
{
    public interface IProductImageRepository : IRepository<ProductImages>
    {
        Task SaveRange(IEnumerable<ProductImages> entities);
    }
}
