using ShopFast.Domain.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Domain.Entities
{
    public class Cart : BaseEntity
    {
        public long Id { get; set; }
        public required string UserId { get; set; }
        //Navigation property to CartItems
        public List<CartItem> CartItems { get; set; } = [];
    }
}
