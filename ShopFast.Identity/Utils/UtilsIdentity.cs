using ShopFast.Application.Contracts.Identity;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Identity.Utils
{
    public class UtilsIdentity : IUtilsIdentity
    {
        public string Decoder(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jsonToken = handler.ReadJwtToken(token);
                var email = jsonToken.Claims.FirstOrDefault(x => x.Type == "email")?.Value;
                if (email == null)
                {
                    return string.Empty;
                }
                return email;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
