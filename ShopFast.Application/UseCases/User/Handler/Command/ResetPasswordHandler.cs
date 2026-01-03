using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Exceptions;
using ShopFast.Application.UseCases.User.Request.Command;
using ShopFast.Application.Validations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.User.Handler.Command
{
    public class ResetPasswordHandler : IRequestHandler<RecoveryPasswordCommand, Result<string>>
    {
        private readonly IAuthService _authService;
        private readonly ILogger<ResetPasswordHandler> _logger;
        public ResetPasswordHandler(IAuthService authService, ILogger<ResetPasswordHandler> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        public async Task<Result<string>> Handle(RecoveryPasswordCommand request, CancellationToken cancellationToken)
        {
            var validator = new RecoveryPasswordValidator();
            var validationResult = await validator.ValidateAsync(request.Reset, cancellationToken);
            if (!validationResult.IsValid)
            {
                //BadRequestException
                return Result.Fail(new BadRequestException("Invalid request", validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }
            _logger.LogInformation("Resetting password for email: {TOKEN}", request.Reset.Token);
            var result = await _authService.ResetPassword(request.Reset.Email,request.Reset.Token, request.Reset.NewPassword);
            if (!result)
            {
                return Result.Fail(new BadRequestException("Invalid token or token has expired", null!));
            }
            return Result.Ok("Password has been reset successfully");
        }
    }
}
