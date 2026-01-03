using Microsoft.EntityFrameworkCore;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.Filters;
using ShopFast.Domain.Entities;
using ShopFast.Persistence.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Persistence.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly ShopFastDbContext _context;

        public ProductRepository(ShopFastDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Product?> GetByIdWithVariants(Guid id)
        {
            return await _context.Product
                .Include(p => p.ProductVariants)
                .Include(p => p.CategoryProducts)
                .FirstOrDefaultAsync(p => p.Id == id);
        }


        public async Task<IEnumerable<Product>> GetFilters(FilterProduct filterProduct)
        {
            var query = _context.Product
                .Include(p => p.ProductImages)
                .Include(f => f.Favorites)
                .Include(p => p.CategoryProducts)
                    .ThenInclude(cp => cp.Category)
                .Include(v => v.ProductVariants)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filterProduct.Category) && filterProduct.Category != "Todos")
            {
                query = query.Where(x => x.CategoryProducts.Any(c => c.Category.Name.Contains(filterProduct.Category)));
            }

            if (filterProduct.Price.HasValue)
            {
                query = query.Where(x => x.Price >= filterProduct.Price.Value);
            }
            else if (filterProduct.MinPrice > 0 || filterProduct.MaxPrice < decimal.MaxValue)
            {
                query = query.Where(x => x.Price >= filterProduct.MinPrice && x.Price <= filterProduct.MaxPrice);
            }
            return await query
                .OrderBy(x => x.Title)
                .Pagination(filterProduct.Page, filterProduct.Size)
                .ToListAsync();
        }



        public Task<int> GetProductCountInCategoryAsync(int categoryId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Product>> GetProductWithIncludes()
        {
            var products = await _context.Product
                .Include(p => p.CategoryProducts)
                    .ThenInclude(cp => cp.Category)
                .Include(p => p.ProductImages)
                .Include(v => v.ProductVariants)
                .AsNoTracking()
                .ToListAsync();

            return products;
        }

        public Task<Product?> GetProductWithIncludesBySlug(string slug)
        {
            return _context.Product
                .Include(p => p.CategoryProducts)
                    .ThenInclude(cp => cp.Category)
                .Include(p => p.ProductImages)
                .Include(p => p.ProductVariants)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Slug == slug);
        }

        public Task<bool> IsProductInCategoryAsync(Guid productId, int categoryId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsProductSkuExistsAsync(string sku, Guid? excludeProductId = null)
        {
            throw new NotImplementedException();
        }

        public async Task<Product> SaveProductWithVariants(Product product)
        {
            //if (product.ProductImages != null && product.ProductImages.Any())
            //{
            //    int order = 1;
            //    foreach (var image in product.ProductImages)
            //    {
            //        image.ImageOrder = order++;
            //    }
            //    _context.ProductImages.AddRange(product.ProductImages);
            //}
            if (product.ProductVariants != null && product.ProductVariants.Any())
            {
                _context.ProductVariant.AddRange(product.ProductVariants);
            }

            await _context.Product.AddAsync(product);

            return product;
        }

        public Task UpdateProductWithVariants(Product product)
        {
            // El producto YA está trackeado

            // =========================
            // 1️⃣ CAMPOS SIMPLES
            // =========================
            _context.Entry(product).State = EntityState.Modified;

            // =========================
            // 2️⃣ CATEGORY PRODUCTS
            // =========================
            foreach (var cp in product.CategoryProducts)
            {
                if (_context.Entry(cp).State == EntityState.Detached)
                    _context.CategoryProduct.Attach(cp);
            }

            // =========================
            // 3️⃣ VARIANTES
            // =========================
            foreach (var variant in product.ProductVariants)
            {
                if (variant.Id == Guid.Empty)
                {
                    variant.Id = Guid.NewGuid();
                    _context.ProductVariant.Add(variant);
                }
                else
                {
                    _context.Entry(variant).State = EntityState.Modified;
                }
            }

            return Task.CompletedTask;
        }


    }
}
