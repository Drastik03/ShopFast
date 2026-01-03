using Microsoft.Extensions.Logging;
using ShopFast.Application.Contracts.Cloud;
using ShopFast.Application.Contracts.Persistence;
using ShopFast.Application.Contracts.Repository;
using ShopFast.Application.DTOs.Product;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.Product.Handler.Command;
using ShopFast.Application.UseCases.Product.Request.Command;
using ShopFast.Application.Validations;
using ShopFast.Persistence.Repositories;
using ShopFast.Persistence.UnitOfWork;
using ShopFast.Test.Utils;

namespace ShopFast.Test.Application.Products
{
    [TestClass]
    public class ProductCreateTest : BaseTest
    {
        [TestMethod]
        public Task CreateProduct_Return404_WhenProductDataIsInvalid()
        {
            return Task.CompletedTask;
        }
    }
}