using FluentResults;
using MediatR;
using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.User.Request.Query
{
    public class CheckStatusQuery : IRequest<Result<CheckStatusResponseDTO>>
    {
    }
}
