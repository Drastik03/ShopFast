using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.DTOs.Auth
{
    public class AuthResponseDTO
    {
        public string Token { get; set; } = string.Empty!;
        public UserDTO User { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
    }
}
