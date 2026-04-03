using System;
using System.Collections.Generic;
using System.Text;

namespace WebBanHang.Application.DTOs
{
    public class ProductSummaryDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public decimal Price { get; set; } = 0;
    }
}
