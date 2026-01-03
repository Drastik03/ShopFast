using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.Contracts.Identity
{
    public interface IAuthService
    {
        Task<UserDTO> GetUserByEmail(string email);
        Task<string> GenerateJwtToken(UserDTO user);
        Task<bool> IsLockedAccount(string email);
        Task<string> GenerateEmailConfirmationToken(string userId);
        Task<string> GenerateTokenForgot(string email);
        Task<string> Login(string email, string password);
        Task<UserDTO> Register(CreateUserDTO userDTO);
        Task<string> ConfirmEmail(string userId, string token);
        Task<string> ResendEmailConfirmation(string userId, string email);
        Task<bool> ResetPassword(string email, string token, string newPassword);
        Task<UserDTO> GetUserById(string userId);
        Task<AuthResponseDTO> RefreshToken();
    }
}
