using Microsoft.AspNetCore.Mvc;
using ShopFast.Api.Utils;
using MediatR;
using ShopFast.Application.DTOs;
using ShopFast.Application.UseCases.User.Request.Command;
using FluentResults.Extensions.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using ShopFast.Application.DTOs.Auth;
using ShopFast.Application.UseCases.User.Request.Query;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ShopFast.Api.Controllers
{
    /// <summary>
    /// Controller for handling authentication-related operations such as user registration and login.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        /// <summary>
        /// Constructor for AuthController.
        /// </summary>
        /// <param name="mediator"></param>
        /// <param name="logger"></param>
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Register a new user.
        /// </summary>
        /// <remarks>
        /// This endpoint allows you to register a new user by providing necessary details such as FullName, email, and password.
        /// </remarks>
        /// <response code="200">
        /// The request was successful, and a JWT token is returned in the response body.
        /// </response>
        /// <response code="400">
        /// The request was invalid, possibly due to missing or incorrect fields in the request body.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        /// <param name="createUserDTO"></param>
        /// <returns>
        /// A JWT token and its expiration time upon successful registration.
        /// </returns>
        // POST api/<AuthController>
        [HttpPost("register")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<TokenDTO>> Register([FromBody] CreateUserDTO createUserDTO)
        {
            var command = new CreateUserCommand()
            {
                User = createUserDTO
            };
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return Ok(result.Value);
        }
        /// <summary>
        /// Login a user and return a JWT token.
        /// </summary>
        /// <remarks>
        /// This endpoint allows a user to log in by providing their email and password. Upon successful authentication, a JWT token is returned which can be used for subsequent requests to protected endpoints.
        /// </remarks>
        /// <response code="200">
        /// The request was successful, and a JWT token is returned in the response body.
        /// </response>
        /// <response code="400">
        /// The request was invalid, possibly due to missing or incorrect fields in the request body.
        /// </response>
        /// <response code="401">
        /// Authentication failed due to invalid credentials.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        /// <param name="loginDTO"></param>
        /// <returns>
        /// A JWT token and its expiration time upon successful authentication.
        /// </returns>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult<TokenDTO>> Login([FromBody] LoginDTO loginDTO)
        {
            var command = new LoginAccessCommand()
            {
                Login = loginDTO
            };
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return Ok(result.Value);
        }

        /// <summary>
        /// Confirm a user's email address.
        /// </summary>
        /// <remarks>
        /// This endpoint is used to confirm a user's email address using a user ID and a confirmation token. It is typically called when a user clicks on a confirmation link sent to their email after registration.
        /// </remarks>
        /// <response code="200">
        /// The email was successfully confirmed.
        /// </response>
        /// <response code="400">
        /// The token is invalid or has expired.
        /// </response>
        /// <response code="404">
        /// The user was not found.
        /// </response>
        /// <response code="409">
        /// The email has already been confirmed.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        /// <param name="userId"></param>
        /// <param name="token"></param>
        /// <returns>
        /// A confirmation message indicating the result of the email confirmation process.
        /// </returns>
        [HttpGet("confirm-email")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> ConfirmEmail([FromQuery] string userId, string token)
        {
            var command = new ConfirmEmailCommand
            {
                UserId = userId,
                Token = token
            };
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return Ok(result);
        }


        //Forgot Password
        /// <summary>
        /// Initiate the password reset process for a user who has forgotten their password.
        /// </summary>
        /// <remarks>
        /// This endpoint allows a user to initiate the password reset process by providing their email address. If the email is associated with an account, a password reset link will be sent to that email address.
        /// </remarks>
        /// <response code="200">
        /// The password reset process was successfully initiated, and a reset link has been sent to the provided email address.
        /// </response>
        /// <response code="400">
        /// The request was invalid, possibly due to missing or incorrect fields in the request body.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        /// <param name="forgotPasswordDTO"></param>
        /// <returns>
        /// A confirmation message indicating that the password reset link has been sent if the email exists in the system.
        /// </returns>
        /// 
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordDTO forgotPasswordDTO)
        {
            var command = new ForgotPasswordCommand
            {
                ForgotPasswordDTO = forgotPasswordDTO
            };
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return Ok(new
            {
                Message = result.Value
            });
        }

        /// <summary>
        /// Reset a user's password using a token sent to their email.
        /// </summary>
        /// <remarks>
        /// This endpoint allows a user to reset their password by providing a valid token, their email address, and the new password. The token is typically sent to the user's email as part of the password reset process initiated through the "forgot-password" endpoint.
        /// </remarks>
        /// <response code="200">
        /// The password was successfully reset.
        /// </response>
        /// <response code="400">
        /// The request was invalid, possibly due to missing or incorrect fields in the request body, or an invalid/expired token.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        /// <param name="resetPassowordDto"></param>
        /// <returns></returns>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]

        public async Task<ActionResult> ResetPassword([FromBody] ResetPassowordDto resetPassowordDto)
        {
            var command = new RecoveryPasswordCommand
            {
                Reset = resetPassowordDto
            };
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return Ok(new
            {
                Message = result.Value
            });
        }

        /// <summary>
        /// Check the status of the authentication service.
        /// </summary>
        /// <remarks>
        /// This endpoint allows you to check the current status of the authentication service to ensure it is operational.
        /// </remarks>
        /// <response code="200">
        /// The authentication service is operational.
        /// </response>
        /// <response code="401">
        /// Unauthorized access to the endpoint.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        ///s <returns></returns>
        [HttpGet("check-status")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> CheckStatus()
        {
            var command = new CheckStatusQuery();
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return Ok(result.Value);
        }

        [HttpGet("refresh-token")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AuthResponseDTO>> Refresh()
        {
            var command = new RefreshTokenQuery();
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return Ok(result.Value);
        }
    }
}
