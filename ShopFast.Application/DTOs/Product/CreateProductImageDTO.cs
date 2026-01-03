using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.DTOs.Product
{
    public class CreateProductImageDTO
    {
        public string ImageUrl { get; set; } = string.Empty;
        public int Order { get; set; } 
        public Guid ProductId { get; set; } = Guid.Empty;
    }
}
