using AutoMapper;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using ShopFast.Application.Contracts.Cloud;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Product;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.Product.Request.Command;
using ShopFast.Application.Validations;
using ShopFast.Domain;
using ShopFast.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Product.Handler.Command
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<ProductDTO>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateProductHandler> _logger;


        public CreateProductHandler(IProductRepository productRepository, ILogger<CreateProductHandler> logger, IUnitOfWork unitOfWork
            , IMapper mapper)
        {
            _productRepository = productRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<ProductDTO>> Handle(
    CreateProductCommand request,
    CancellationToken cancellationToken)
        {
   
            var validator = new ProductValidator();
            var validationResult = await validator.ValidateAsync(
                request.CreateProductDTO,
                cancellationToken
            );

            if (!validationResult.IsValid)
            {
                return Result.Fail(
                    new BadRequestException(
                        "Validation errors occurred.",
                        validationResult.Errors
                            .Select(e => e.ErrorMessage)
                            .ToList()
                    )
                );
            }

            var productEntity = _mapper.Map<Domain.Entities.Product>(
                request.CreateProductDTO
            );


            if (request.CreateProductDTO.Variants != null &&
                request.CreateProductDTO.Variants.Any())
            {
                productEntity.ProductVariants =
                    _mapper.Map<List<ProductVariant>>(
                        request.CreateProductDTO.Variants
                    );

                foreach (var variant in productEntity.ProductVariants)
                {
                    variant.ProductId = productEntity.Id;
                }
            }


            await _productRepository.SaveProductWithVariants(productEntity);
            await _unitOfWork.Commit();

            _logger.LogInformation(
                "Product created successfully with ID: {ProductId}",
                productEntity.Id
            );

            var productDto = _mapper.Map<ProductDTO>(productEntity);
            return Result.Ok(productDto);
        }


    }
}