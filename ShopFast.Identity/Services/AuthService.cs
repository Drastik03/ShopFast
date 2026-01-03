using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShopFast.Application.Contracts.Identity;
using ShopFast.Application.Contracts.Notification;
using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Auth;
using ShopFast.Identity.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Identity.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly IUserService _userService;
        public AuthService(UserManager<User> userManager, SignInManager<User> signInManager, IConfiguration configuration, IUserService userService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _userService = userService;
        }

        public async Task<string> ConfirmEmail(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return "User not found";
            }

            var isEmailConfirmed = await _userManager.IsEmailConfirmedAsync(user);
            if (isEmailConfirmed)
            {
                return "Email already confirmed";
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
            {
                return "Invalid token";
            }

            return "Email confirm success";
        }

        public async Task<string> Login(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return null!;

            if (await _userManager.IsLockedOutAsync(user))
                return "Account is locked";

            var result = await _userManager.CheckPasswordAsync(user, password);
            if (!result)
            {
                await _userManager.AccessFailedAsync(user);
                return "Invalid credentials";
            }
            await _userManager.ResetAccessFailedCountAsync(user);

            var userDTO = new UserDTO
            {
                Id = user.Id,
                Name = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!
            };

            return await GenerateJwtToken(userDTO);
        }

        public async Task<UserDTO> Register(CreateUserDTO userDTO)
        {
            User user = new()
            {
                Email = userDTO.Email,
                UserName = userDTO.Email,
                FirstName = userDTO.Name,
                LastName = userDTO.LastName,
            };
            var result = await _userManager.CreateAsync(user, userDTO.Password);
            if (!result.Succeeded)
            {
                return null!;
            }
            var userDto = new UserDTO
            {
                Id = user.Id,
                Name = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };
            await _userManager.AddToRoleAsync(user, "User");
            return userDto;
        }

        public async Task<string> GenerateJwtToken(UserDTO user)
        {
            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Name, user.Name),
                new Claim(JwtRegisteredClaimNames.FamilyName, user.LastName)
            };
            var role = await _userManager.GetRolesAsync(new User { Id = user.Id });
            claims.AddRange(role.Select(r => new Claim(ClaimTypes.Role, r)));
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration.GetValue<string>("JwtSettings:SecretKey")!)
                );
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
            var tokenDescriptor = new JwtSecurityToken(
                audience: _configuration["JwtSettings:Audience"],
                issuer: _configuration["JwtSettings:Issuer"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        public Task<string> ResendEmailConfirmation(string userId, string email)
        {
            throw new NotImplementedException();
        }

        public async Task<string> GenerateEmailConfirmationToken(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return null!;
            }
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            return token;
        }

        public async Task<bool> IsLockedAccount(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return false;
            return await _userManager.IsLockedOutAsync(user);
        }

        public async Task<string> GenerateTokenForgot(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return string.Empty;
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            return token;
        }

        public async Task<bool> ResetPassword(string email, string token, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return false;

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
            return result.Succeeded;
        }

        public async Task<UserDTO> GetUserByEmail(string email)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Email == email);
            //Incde roles
            var roles = await _userManager.GetRolesAsync(user!);
            if (user == null)
            {
                return null!;
            }
            return new UserDTO
            {
                Id = user.Id,
                Name = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                Roles = roles.ToList()  
            };
        }

        public async Task<UserDTO> GetUserById(string userId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if(user == null)
            {
                return null!;
            }
            var roles = await _userManager.GetRolesAsync(user);
            return new UserDTO
            {
                Id = user.Id,
                Name = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                Roles = roles.ToList()
            };
        }

        public async Task<AuthResponseDTO?> RefreshToken()
        {
            var userId = _userService.GetUserId();
            if (userId is null)
                return null;

            var user = await GetUserById(userId);
            if (user is null)
                return null;


            var token = await GenerateJwtToken(user);
            var minutes = _configuration.GetValue<int>("JwtSettings:ExpireMinutes");
            var expiresAt = DateTime.UtcNow.AddMinutes(minutes);
            return new AuthResponseDTO
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = user
            };
        }

    }
}