using System;
using System.Collections.Generic;
using System.Text;

namespace WebBanHang.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; } = 0;

        public Inventory Inventory { get; set; }
    }
}
