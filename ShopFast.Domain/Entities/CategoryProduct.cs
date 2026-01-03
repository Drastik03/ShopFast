using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Domain.Entities
{
    public class CategoryProduct
    {
        public int CategoryId { get; set; }
        public Guid ProductId { get; set; }

        public Category Category { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
