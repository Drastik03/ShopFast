using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.Product.Request.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Product.Handler.Command
{
    internal class DeleteProductHandler : IRequestHandler<DeleteProductCommand,Result>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteProductHandler> _logger;

        public DeleteProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork, ILogger<DeleteProductHandler> logger)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var product = await _productRepository.GetById(request.Id);
                if (product == null)
                {
                    _logger.LogWarning("Product with ID {ProductId} not found", request.Id);
                    return Result.Fail(new NotFoundException($"Product with id {request.Id} not found.", HttpStatusCode.NotFound));
                }
                await _productRepository.Delete(product);
                await _unitOfWork.Commit();
                return Result.Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product with ID {ProductId}", request.Id);
                await _unitOfWork.Rollback();
                throw;
            }
        }
    }
}