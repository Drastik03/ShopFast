using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Notification;
using ShopFast.Application.DTOs;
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
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, Result<TokenDTO>>
    {
        private readonly IAuthService _authService;
        private readonly INotificationEmail _notificationEmail;
        private readonly ILogger<CreateUserHandler> _logger;

        public CreateUserHandler(IAuthService authService, INotificationEmail notificationEmail, ILogger<CreateUserHandler> logger)
        {
            _authService = authService;
            _notificationEmail = notificationEmail;
            _logger = logger;
        }

        public async Task<Result<TokenDTO>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var validate = new UserCreateValidator();
            var validationResult = await validate.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result.Fail(new BadRequestException("One or more validation errors occurred.",
                                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                                    ));
            }
            var result = await _authService.Register(request.User);
            if (result == null)
            {
                return Result.Fail(new BadRequestException("User registration failed. The email might already be in use.", null));
            }

            var token = await _authService.GenerateJwtToken(result);
            var tokenDto = new TokenDTO
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddHours(1)
            };
            // Generate email confirmation token
            var tokenForEmail = await _authService.GenerateEmailConfirmationToken(result.Id);

            _logger.LogInformation("User registered successfully. Sending confirmation email to {Email}", result.Email);
            _logger.LogInformation("Token for email confirmation: {Token}", tokenForEmail);

            await _notificationEmail.SendEmailConfirmation(result.Id, result.Email, tokenForEmail);

            return Result.Ok(tokenDto);
        }
    }
}