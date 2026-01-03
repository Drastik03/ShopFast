using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Notification;
using ShopFast.Application.UseCases.User.Request.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.UseCases.User.Handler.Command
{
    public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, Result<string>>
    {
        private readonly IAuthService _authService;
        private readonly INotificationEmail _notificationEmail;
        private readonly ILogger<ForgotPasswordHandler> _logger;
        public ForgotPasswordHandler(IAuthService authService, INotificationEmail notificationEmail,ILogger<ForgotPasswordHandler> logger)
        {
            _authService = authService;
            _notificationEmail = notificationEmail;
            _logger = logger;
        }

        public async Task<Result<string>> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var token = await _authService.GenerateTokenForgot(request.ForgotPasswordDTO.Email);
            await _notificationEmail.SendPasswordReset(request.ForgotPasswordDTO.Email,token);
            _logger.LogInformation("Password reset token generated and email sent to: {TOKEN}", token);
            return Result.Ok("If a user with that email exists, a password reset link has been sent.");
        }
    }
}
