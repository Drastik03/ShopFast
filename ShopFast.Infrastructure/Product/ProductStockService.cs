using FluentResults;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.Contracts.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class ProductStockService : IProductStockService
{
    private readonly IProductRepository _productRepository;

    public ProductStockService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result> DecreaseStockAsync(Guid productId, Guid variantId, int quantity)
    {
        if (quantity <= 0)
            return Result.Fail("Quantity must be greater than zero");

        var product = await _productRepository.GetByIdWithVariants(productId);
        if (product == null)
            return Result.Fail("Producto no encontrado");

        var variant = product.ProductVariants
            .FirstOrDefault(v => v.Id == variantId);

        if (variant == null)
            return Result.Fail("Variante no encontrada");

        if (variant.Stock < quantity)
            return Result.Fail($"Stock insuficiente. Disponible: {variant.Stock}");

        variant.Stock -= quantity;

        await _productRepository.Update(product);

        return Result.Ok();
    }

    public async Task<Result> IncreaseStockAsync(Guid productId, Guid variantId, int quantity)
    {
        if (quantity <= 0)
            return Result.Fail("Quantity must be greater than zero");

        var product = await _productRepository.GetByIdWithVariants(productId);
        if (product == null)
            return Result.Fail("Producto no encontrado");

        var variant = product.ProductVariants
            .FirstOrDefault(v => v.Id == variantId);

        if (variant == null)
            return Result.Fail("Variante no encontrada");

        variant.Stock += quantity;

        await _productRepository.Update(product);

        return Result.Ok();
    }
}