using ShopFast.Application.Filters;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Contracts.Repository
{
    public interface IProductRepository : IRepository<Product>
    {
        public Task<IEnumerable<Product>> GetFilters(FilterProduct filterProduct);
        public Task<List<Product>> GetProductWithIncludes();
        public Task<Product> SaveProductWithVariants(Product product);
        public Task<Product?> GetProductWithIncludesBySlug(string slug);
        public Task<bool> IsProductInCategoryAsync(Guid productId, int categoryId);
        public Task<bool> IsProductSkuExistsAsync(string sku, Guid? excludeProductId = null);
        public Task<int> GetProductCountInCategoryAsync(int categoryId);
        public Task<Product?> GetByIdWithVariants(Guid id);
        public Task UpdateProductWithVariants(Product product);


    }
}
