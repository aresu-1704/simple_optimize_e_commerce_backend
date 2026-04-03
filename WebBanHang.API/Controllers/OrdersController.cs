using Microsoft.AspNetCore.Mvc;
using WebBanHang.Application.DTOs;
using WebBanHang.Application.Interfaces.Services;
using WebBanHang.Domain.Entities;

namespace WebBanHang.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            // 1. Lấy Idempotency Key từ Header (quan trọng để tránh double-charge/duplicate order)
            if (!Request.Headers.TryGetValue("X-Idempotency-Key", out var idempotencyKey) || string.IsNullOrEmpty(idempotencyKey))
            {
                return BadRequest(new { message = "X-Idempotency-Key header is required." });
            }

            // 2. Lấy UserId từ Item (do JwtMiddleware/UserValidationMiddleware set)
            if (!HttpContext.Items.TryGetValue("UserId", out var userIdObj) || userIdObj is not Guid userId)
            {
                return Unauthorized(new { message = "Bạn cần đăng nhập để thực hiện đặt hàng." });
            }

            try
            {
                var order = new Order
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    Items = dto.Items.Select(i => new OrderItem
                    {
                        Id = Guid.NewGuid(),
                        ProductId = i.ProductId,
                        Quantity = i.Quantity
                    }).ToList()
                };

                // Gọi Service xử lý nghiệp vụ (Idempotency, Inventory deduction, Transaction)
                var result = await _orderService.CreateOrderAsync(order, idempotencyKey!);
                
                return Ok(new { 
                    message = "Đặt hàng thành công.", 
                    orderId = result?.Id, 
                    totalPrice = result?.TotalPrice 
                });
            }
            catch (Exception ex)
            {
                // Trả về lỗi nghiệp vụ (hết hàng, đã xử lý idempotency, v.v.)
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] Guid? cursorId, [FromQuery] DateTime? cursorDate, [FromQuery] int limit = 10)
        {
            var result = await _orderService.GetOrdersCursorAsync(cursorId, cursorDate, limit);
            return Ok(result);
        }
    }
}
