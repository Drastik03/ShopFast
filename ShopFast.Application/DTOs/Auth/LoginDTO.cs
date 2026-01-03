namespace ShopFast.Application.DTOs.Auth
{
    /// <summary>
    /// Data Transfer Object (DTO) for representing an authentication token and its expiration time.
    /// </summary>
    public class LoginDTO
    {
        /// <summary>
        /// The user's email address. 
        /// </summary>
        public string Email { get; set; } = string.Empty!;
        /// <summary>
        /// The user's password. 
        /// </summary>
        public string Password { get; set; } = string.Empty!;
    }
}
