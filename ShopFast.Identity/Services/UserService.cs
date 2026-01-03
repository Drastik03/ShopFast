using Microsoft.AspNetCore.Http;
using ShopFast.Application.Contracts.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Identity.Services
{
    public class UserService : IUserService
    {
        private readonly IHttpContextAccessor _httpContextAcccssor;


        public UserService(IHttpContextAccessor httpContextAcccssor)
        {
            _httpContextAcccssor = httpContextAcccssor;
        }

        public string GetUserId()
        {
            return _httpContextAcccssor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }
    }
}
