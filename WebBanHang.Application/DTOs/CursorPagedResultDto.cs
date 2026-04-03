using System;
using System.Collections.Generic;

namespace WebBanHang.Application.DTOs
{
    public class CursorPagedResultDto<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public string? NextCursor { get; set; }
    }
}
