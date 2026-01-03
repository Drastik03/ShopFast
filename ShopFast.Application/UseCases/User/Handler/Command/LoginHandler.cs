using FluentResults;
using MediatR;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Auth;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.User.Request.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.User.Handler.Command
{
    public class LoginHandler : IRequestHandler<LoginAccessCommand, Result<AuthResponseDTO>>
    {
        private readonly IAuthService _authService;

        public LoginHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<Result<AuthResponseDTO>> Handle(LoginAccessCommand request, CancellationToken cancellationToken)
        {
            var result = await _authService.Login(request.Login.Email, request.Login.Password);
            var isLocked = await _authService.IsLockedAccount(request.Login.Email);
            if (isLocked)
            {
                return Result.Fail(new BadRequestException("Account is locked due to multiple failed login attempts. Please try again later.", null!));
            }
            if (result == null || result == "Invalid credentials")
            {
                return Result.Fail(new UnauthorizeException("Invalid email or password."));
            }
            if (result == "Account is locked")
            {
                return Result.Fail(new BadRequestException("Account is locked due to multiple failed login attempts. Please try again later.", null!));
            }
            var user = await _authService.GetUserByEmail(request.Login.Email);
            return Result.Ok(new AuthResponseDTO
            {
                Token = result,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                User = user
            });
        }
    }
}
