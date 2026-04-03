using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Domain.Common;

namespace WebBanHang.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = UserRoles.Customer;
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
