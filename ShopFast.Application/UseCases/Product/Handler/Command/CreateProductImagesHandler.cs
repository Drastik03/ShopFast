using AutoMapper;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using ShopFast.Application.Contracts.Cloud;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.Product.Request.Command;
using ShopFast.Domain.Entities;

namespace ShopFast.Application.UseCases.Product.Handler.Command
{
    public class CreateProductImagesHandler : IRequestHandler<UploadProductImageCommand, Result<Unit>>
    {
        private readonly IProductImageRepository _productImageRepository;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<CreateProductImagesHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICloud _cloud;
        private const string productContainer = "products";

        public CreateProductImagesHandler(
            IProductImageRepository productImageRepository,
            ILogger<CreateProductImagesHandler> logger,
            IUnitOfWork unitOfWork,
            ICloud cloud,
            IProductRepository productRepository)
        {
            _productImageRepository = productImageRepository;
            _productRepository = productRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _cloud = cloud;
        }

        public async Task<Result<Unit>> Handle(UploadProductImageCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetById(request.ProductId);
            if (product is null)
            {
                _logger.LogWarning("Producto con ID {ProductId} no encontrado", request.ProductId);
                return Result.Fail(new NotFoundException(
                    $"Product with id {request.ProductId} not found.",
                    System.Net.HttpStatusCode.NotFound
                ));
            }

            product.ProductImages ??= new List<ProductImages>();
            int currentOrder = product.ProductImages.Count;

            foreach (var file in request.FileDto)
            {
                if (file.Content == null || !file.Content.CanRead)
                {
                    _logger.LogWarning("Archivo inválido para el producto {ProductId}", product.Id);
                    continue;
                }

                try
                {
                    var imageUrl = await _cloud.AddFileAsync(productContainer, file);

                    var productImage = new ProductImages
                    {
                        ImageUrl = imageUrl,
                        ImageOrder = ++currentOrder,
                        ProductId = product.Id
                    };

                    product.ProductImages.Add(productImage);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al subir imagen para el producto {ProductId}", product.Id);
                    return Result.Fail("Error al subir una o más imágenes.");
                }
            }

            // Guardar imágenes
            await _productImageRepository.SaveRange(product.ProductImages);
            await _unitOfWork.Commit();

            _logger.LogInformation("Imágenes subidas correctamente para el producto {ProductId}", product.Id);
            return Result.Ok(Unit.Value);
        }

    }
}