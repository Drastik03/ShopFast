namespace ShopFast.Application.DTOs.Auth
{
    /// <summary>
    /// Data Transfer Object for resetting a user's password.
    /// </summary>
    public class ResetPassowordDto
    {
        /// <summary>
        /// The email address associated with the user account requesting a password reset.
        /// </summary>
        public required string Email { get; set; }
        /// <summary>
        /// The token used to verify the password reset request.
        /// </summary>
        public required string Token { get; set; }
        /// <summary>
        /// The new password to be set for the user account.
        /// </summary>
        public required string NewPassword { get; set; }
        /// <summary>
        /// Confirmation of the new password to ensure it matches the intended password.
        /// </summary>
        public required string ConfirmPassword { get; set; }
    }
}
