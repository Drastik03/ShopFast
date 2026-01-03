using FluentResults;
using MediatR;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.User.Request.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.User.Handler.Command
{
    public class ConfirmEmailHandler : IRequestHandler<ConfirmEmailCommand, Result<string>>
    {
        private readonly IAuthService _authService;

        public ConfirmEmailHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<Result<string>> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var result = await _authService.ConfirmEmail(request.UserId, request.Token);

            const string UserNotFound = "User not found";
            const string InvalidToken = "Invalid token";
            const string EmailConfirmed = "Email already confirmed";

            if (result == UserNotFound || result == InvalidToken)
            {
                return Result.Fail(new BadRequestException(result, null));
            }

            if (result == EmailConfirmed)
            {
                return Result.Fail(new ConflictException(result));
            }

            return Result.Ok(result);
        }

    }
}
