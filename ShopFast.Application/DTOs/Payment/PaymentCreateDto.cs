using System;
using System.Collections.Generic;
using ShopFast.Application.DTOs;

namespace ShopFast.Application.DTOs.Payment
{
    public class PaymentCreateDto
    {
        public Guid ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductDescription { get; set; }
        public string? ImageUrl { get; set; }
        public long Amount { get; set; }
        public string? Currency { get; set; }
        public Guid VariantId { get; set; }
        public int Quantity { get; set; }
    }
}
