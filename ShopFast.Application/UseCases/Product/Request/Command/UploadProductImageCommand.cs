using FluentResults;
using MediatR;
using ShopFast.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.Product.Request.Command
{
    public class UploadProductImageCommand : IRequest<Result<Unit>>
    {
        public required Guid ProductId { get; set; }
        public List<FileUploadDTO> FileDto { get; set; } = [];
    }
}
