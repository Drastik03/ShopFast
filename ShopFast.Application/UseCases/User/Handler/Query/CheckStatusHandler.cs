using FluentResults;
using MediatR;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Auth;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.User.Request.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.User.Handler.Query
{
    public class CheckStatusHandler : IRequestHandler<CheckStatusQuery, Result<CheckStatusResponseDTO>>
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService; 

        public CheckStatusHandler(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        public async Task<Result<CheckStatusResponseDTO>> Handle(CheckStatusQuery request, CancellationToken cancellationToken)
        {
            var userId = _userService.GetUserId();
            var user = await _authService.GetUserById(userId!);
            if (userId == null)
            {
                return Result.Fail(new UnauthorizeException("User is not authenticated."));
            }
            else
            {
                var isEmailConfirmed = await _authService.IsLockedAccount(userId);
                return Result.Ok(new CheckStatusResponseDTO
                {
                    IsLocked = isEmailConfirmed,
                    User = user
                });
            }
        }
    }
}
