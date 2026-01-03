using FluentResults;
using MediatR;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.DTOs.Product;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.Product.Request.Command;
using ShopFast.Application.Validations;
using ShopFast.Domain.Entities;
using ShopFast.Domain.Enums;
using System;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Product.Handler.Command
{
    public class UpdateProductHandler
        : IRequestHandler<UpdateProductCommand, Result<Guid>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateProductHandler(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
    UpdateProductCommand request,
    CancellationToken cancellationToken)
        {

            var product = await _productRepository
                .GetByIdWithVariants(request.ProductId);

            if (product is null)
                return Result.Fail(new NotFoundException("Producto no encontrado", HttpStatusCode.NotFound));

            var dto = new UpdateProductDto
            {
                Title = product.Title,
                Description = product.Description,
                Slug = product.Slug,
                Price = product.Price,
                DiscountPrice = product.DiscountPrice,
                ProductType = product.ProductType,
                CategoryIds = product.CategoryProducts
                    .Select(c => c.CategoryId)
                    .ToList(),
                Variants = product.ProductVariants.Select(v =>
                {
                    Enum.TryParse<Size>(v.Size, out var size);

                    return new CreateProductVariantDTO
                    {
                        Id = v.Id,
                        Stock = v.Stock,
                        ExtraPrice = v.ExtraPrice,
                        Material = v.Material,
                        ShoeSize = v.ShoeSize,
                        Size = size,
                        ColorName = v.ColorName,
                        ColorHex = v.ColorHex
                    };
                }).ToList()
            };

            request.PatchDoc.ApplyTo(dto);
            product.Title = dto.Title;
            product.Description = dto.Description;
            product.Slug = dto.Slug;
            product.Price = dto.Price;
            product.DiscountPrice = dto.DiscountPrice;
            product.ProductType = dto.ProductType;

            product.CategoryProducts.RemoveAll(
                cp => !dto.CategoryIds.Contains(cp.CategoryId)
            );

            var existingCategoryIds = product.CategoryProducts
                .Select(cp => cp.CategoryId)
                .ToHashSet();

            foreach (var categoryId in dto.CategoryIds)
            {
                if (!existingCategoryIds.Contains(categoryId))
                {
                    product.CategoryProducts.Add(new CategoryProduct
                    {
                        ProductId = product.Id,
                        CategoryId = categoryId
                    });
                }
            }

            var dtoVariantIds = dto.Variants
                .Where(v => v.Id != Guid.Empty)
                .Select(v => v.Id)
                .ToHashSet();

            product.ProductVariants.RemoveAll(
                v => !dtoVariantIds.Contains(v.Id)
            );

            foreach (var vDto in dto.Variants)
            {
                var variant = product.ProductVariants
                    .FirstOrDefault(v => v.Id == vDto.Id);

                if (variant != null)
                {
                    variant.Stock = vDto.Stock;
                    variant.ExtraPrice = vDto.ExtraPrice;
                    variant.Material = vDto.Material;
                    variant.ShoeSize = vDto.ShoeSize;
                    variant.Size = vDto.Size.HasValue
                        ? vDto.Size.Value.ToString()
                        : null;
                    variant.ColorName = vDto.ColorName;
                    variant.ColorHex = vDto.ColorHex;
                }
                else
                {
                    product.ProductVariants.Add(new ProductVariant
                    {
                        Id = vDto.Id == Guid.Empty
                            ? Guid.NewGuid()
                            : vDto.Id,
                        ProductId = product.Id,
                        Stock = vDto.Stock,
                        ExtraPrice = vDto.ExtraPrice,
                        Material = vDto.Material,
                        ShoeSize = vDto.ShoeSize,
                        Size = vDto.Size.HasValue
                            ? vDto.Size.Value.ToString()
                            : null,
                        ColorName = vDto.ColorName!,
                        ColorHex = vDto.ColorHex
                    });
                }
            }


            await _productRepository.UpdateProductWithVariants(product);
            await _unitOfWork.Commit();

            return Result.Ok(product.Id);
        }

    }
}
