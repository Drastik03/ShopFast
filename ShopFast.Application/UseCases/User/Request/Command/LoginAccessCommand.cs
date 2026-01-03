using FluentResults;
using MediatR;
using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.User.Request.Command
{
    public class LoginAccessCommand : IRequest<Result<AuthResponseDTO>>
    {
        public LoginDTO Login { get; set; } = null!;
    }
}
