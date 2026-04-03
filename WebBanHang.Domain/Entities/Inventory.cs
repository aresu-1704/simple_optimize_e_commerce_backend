using System;
using System.Collections.Generic;
using System.Text;

namespace WebBanHang.Domain.Entities
{
    public class Inventory
    {
        public Guid ProductId { get; set; }
        public int Stock { get; set; }
    }
}
