namespace ShopFast.Application.DTOs.Auth
{
    /// <summary>
    /// Data Transfer Object for initiating a forgot password request.
    /// </summary>
    public class ForgotPasswordDTO
    {
        /// <summary>
        /// The email address of the user who has forgotten their password.
        /// </summary>
        public string Email { get; set; } = null!;
    }
}
