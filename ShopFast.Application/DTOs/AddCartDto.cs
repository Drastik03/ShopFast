using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Application.DTOs
{
    public class AddCartDto
    {
        public Guid ProductId { get; set; } = Guid.Empty;
        public Guid VariantId { get; set; } = Guid.Empty;
        public int Quantity { get; set; }
    }
}
