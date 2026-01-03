using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.DTOs.Auth
{
    public class CheckStatusResponseDTO
    {
        public UserDTO User { get; set; } = null!;
        public bool IsLocked { get; set; }
    }
}
