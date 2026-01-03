namespace ShopFast.Application.DTOs
{
    /// <summary>
    /// Data Transfer Object (DTO) for representing an authentication token and its expiration time.
    /// </summary>
    public class TokenDTO
    {
        /// <summary>
        /// The JWT token string.
        /// </summary>
        public string Token { get; set; } = string.Empty;
        /// <summary>
        /// The expiration time of the token.
        /// </summary>
        public DateTime Expiration { get; set; }
    }
}
