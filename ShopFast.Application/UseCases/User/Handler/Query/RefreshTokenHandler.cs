using FluentResults;
using MediatR;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.DTOs.Auth;
using ShopFast.Application.UseCases.User.Request.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.User.Handler.Query
{
    public class RefreshTokenHandler : IRequestHandler<RefreshTokenQuery, Result<AuthResponseDTO>>
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public RefreshTokenHandler(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        public async Task<Result<AuthResponseDTO>> Handle(RefreshTokenQuery request, CancellationToken cancellationToken)
        {
            var result = await _authService.RefreshToken();
            if (result == null)
                throw new UnauthorizedAccessException("Invalid refresh token");
            return new AuthResponseDTO
            {
                Token = result.Token,
                ExpiresAt = result.ExpiresAt,
                User = result.User
            };
        }

    }
}
