using System;
using System.Linq;
using System.Threading.Tasks;
using WebBanHang.Application.DTOs;
using WebBanHang.Application.Interfaces.Caching;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Application.Interfaces.Services;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cache;

        public OrderService(IUnitOfWork unitOfWork, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task<Order?> CreateOrderAsync(Order order, string idempotencyKey)
        {
            string cacheKey = $"idempotency:order:{idempotencyKey}";
            var currentState = await _cache.GetAsync<string>(cacheKey);

            if (!string.IsNullOrEmpty(currentState))
            {
                if (currentState == "Processing")
                {
                    throw new Exception("Order is being processed.");
                }
                
                if (currentState == "Completed")
                {
                    throw new Exception($"Idempotency key {idempotencyKey} has already been completed.");
                }
            }

            await _cache.SetAsync(cacheKey, "Processing", TimeSpan.FromMinutes(5));

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                decimal total = 0;
                foreach (var item in order.Items)
                {
                    // 1. Trừ tồn kho
                    bool isDeducted = await _unitOfWork.Inventories.TryDeductStockAsync(item.ProductId, item.Quantity);
                    if (!isDeducted)
                    {
                        throw new Exception($"Sản phẩm có ID {item.ProductId} không đủ tồn kho hoặc đã hết hàng.");
                    }

                    // 2. Lấy giá sản phẩm thực tế từ Database để tính TotalPrice
                    var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                    if (product == null)
                    {
                        throw new Exception($"Sản phẩm {item.ProductId} không tồn tại.");
                    }

                    item.Price = product.Price;
                    total += item.Price * item.Quantity;
                }

                order.TotalPrice = total;
                order.IdempotencyKey = idempotencyKey;
                
                if (order.CreatedAt == default)
                {
                    order.CreatedAt = DateTime.UtcNow;
                }

                await _unitOfWork.Orders.AddAsync(order);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                await _cache.SetAsync(cacheKey, "Completed", TimeSpan.FromDays(1));
                
                return order;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();

                await _cache.RemoveAsync(cacheKey);
                throw;
            }
        }

        public async Task<CursorPagedResultDto<Order>> GetOrdersCursorAsync(Guid? cursorId, DateTime? cursorDate, int limit)
        {
            var paginatedOrders = (await _unitOfWork.Orders.GetOrdersCursorAsync(cursorId, cursorDate, limit)).ToList();

            string? nextCursorValue = null;
            if (paginatedOrders.Count == limit)
            {
                var lastOrder = paginatedOrders.Last();
                nextCursorValue = $"{lastOrder.CreatedAt:O}|{lastOrder.Id}";
            }

            return new CursorPagedResultDto<Order>
            {
                Items = paginatedOrders,
                NextCursor = nextCursorValue
            };
        }
    }
}
