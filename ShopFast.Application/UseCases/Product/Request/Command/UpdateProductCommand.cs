using FluentResults;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;
using ShopFast.Application.DTOs.Product;
using System;

namespace ShopFast.Application.UseCases.Product.Request.Command
{
    public class UpdateProductCommand : IRequest<Result<Guid>>
    {
        public Guid ProductId { get; set; }
        public JsonPatchDocument<UpdateProductDto> PatchDoc { get; set; } = null!;
    }
}
