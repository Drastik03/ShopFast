using FluentResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Contracts.Service
{
    public interface IProductStockService
    {
        Task<Result> DecreaseStockAsync(Guid productId, Guid variantId, int quantity);
        Task<Result> IncreaseStockAsync(Guid productId, Guid variantId, int quantity);
    }
}
