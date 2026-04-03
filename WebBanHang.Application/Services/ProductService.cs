using System;
using System.Collections.Generic;
using System.Text;
using WebBanHang.Application.DTOs;
using WebBanHang.Application.Interfaces.Caching;
using WebBanHang.Application.Interfaces.Repositories;
using WebBanHang.Application.Interfaces.Services;
using WebBanHang.Domain.Entities;

namespace WebBanHang.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cache;
        private readonly IBloomFilterService _bloomFilter;
        private const string ProductCacheKey = "all_products";

        public ProductService(IUnitOfWork unitOfWork, ICacheService cache, IBloomFilterService bloomFilter)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
            _bloomFilter = bloomFilter;
        }

        // public async Task<IEnumerable<ProductSummaryDto>> GetAllAsync()
        // {
        //     string listKey = "products_summary_list";

        //     var cachedList = await _cache.GetAsync<IEnumerable<ProductSummaryDto>>(listKey);
        //     if (cachedList != null) return cachedList;

        //     var products = await _unitOfWork.Products.GetSummariesAsync();

        //     if (products != null)
        //     {
        //         await _cache.SetAsync(listKey, products, TimeSpan.FromMinutes(10));
        //     }

        //     return products;
        // }

        public async Task<CursorPagedResultDto<ProductSummaryDto>> GetSummariesCursorAsync(Guid? cursor, int limit)
        {
            string cacheKey = $"products_cursor:{cursor}_limit:{limit}";
            
            return (await GetOrSetWithLockAsync(cacheKey, async () =>
            {
                var products = (await _unitOfWork.Products.GetSummariesCursorAsync(cursor, limit)).ToList();

                string? nextCursorValue = null;
                if (products.Count == limit)
                {
                    nextCursorValue = products.Last().Id.ToString();
                }

                return new CursorPagedResultDto<ProductSummaryDto>
                {
                    Items = products,
                    NextCursor = nextCursorValue
                };
            }, TimeSpan.FromMinutes(10)))!;
        }

        private async Task<T?> GetOrSetWithLockAsync<T>(string key, Func<Task<T?>> dbFetch, TimeSpan? expiration = null)
        {
            int maxRetry = 10;
            int retryDelayMs = 300;
            string lockKey = $"lock:{key}";
            string lockValue = Guid.NewGuid().ToString();

            for (int i = 0; i < maxRetry; i++)
            {
                var cached = await _cache.GetAsync<T>(key);
                if (cached != null) return cached;

                if (await _cache.AcquireLockAsync(lockKey, lockValue, TimeSpan.FromSeconds(15)))
                {
                    try
                    {
                        cached = await _cache.GetAsync<T>(key);
                        if (cached != null) return cached;

                        var data = await dbFetch();
                        if (data != null)
                        {
                            await _cache.SetAsync(key, data, expiration);
                        }
                        return data;
                    }
                    finally
                    {
                        await _cache.ReleaseLockAsync(lockKey, lockValue);
                    }
                }

                await Task.Delay(retryDelayMs);
            }

            return await dbFetch();
        }

        public async Task CreateProductAsync(Product product, int initialStock)
        {
            await _unitOfWork.Products.AddAsync(product);

            var inventory = new Inventory
            {
                ProductId = product.Id,
                Stock = initialStock
            };
            await _unitOfWork.Inventories.AddAsync(inventory);

            await _unitOfWork.SaveChangesAsync();

            await _bloomFilter.AddAsync(product.Id);

            await _cache.RemoveAsync(ProductCacheKey);
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            if (!await _bloomFilter.ExistsAsync(id))
            {
                return null;
            }

            string itemKey = $"product:{id}";
            return await GetOrSetWithLockAsync(itemKey, async () =>
            {
                return await _unitOfWork.Products.GetProductWithInventoryAsync(id);
            }, TimeSpan.FromHours(1));
        }
    }
}
