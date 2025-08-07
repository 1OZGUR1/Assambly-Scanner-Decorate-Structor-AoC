using AssamblyHelperApp.Core;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace AssamblyHelperApp.Decorators;

public class CachingOrderServiceDecorator : IOrderService
{
    private readonly IOrderService _inner;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CachingOrderServiceDecorator> _logger;
    private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

    public CachingOrderServiceDecorator(
        IOrderService inner,
        IMemoryCache cache,
        ILogger<CachingOrderServiceDecorator> logger)
    {
        _inner = inner;
        _cache = cache;
        _logger = logger;
    }

    public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
    {
        // Create operations are not cached
        _logger.LogInformation("Creating order - bypassing cache");
        var result = await _inner.CreateOrderAsync(request);

        // Invalidate related cache entries
        InvalidateOrderCache(result.Id);

        return result;
    }

    public async Task<Order> GetOrderByIdAsync(int orderId)
    {
        var cacheKey = $"order_{orderId}";

        if (_cache.TryGetValue(cacheKey, out Order? cachedOrder))
        {
            _logger.LogInformation("Cache hit for order {OrderId}", orderId);
            return cachedOrder!;
        }

        _logger.LogInformation("Cache miss for order {OrderId} - fetching from service", orderId);
        var order = await _inner.GetOrderByIdAsync(orderId);

        if (order != null)
        {
            _cache.Set(cacheKey, order, _cacheExpiration);
            _logger.LogInformation("Cached order {OrderId} for {Minutes} minutes",
                orderId, _cacheExpiration.TotalMinutes);
        }

        return order;
    }

    public async Task<bool> CancelOrderAsync(int orderId)
    {
        _logger.LogInformation("Cancelling order {OrderId} - invalidating cache", orderId);
        var result = await _inner.CancelOrderAsync(orderId);

        if (result)
        {
            InvalidateOrderCache(orderId);
        }

        return result;
    }

    private void InvalidateOrderCache(int orderId)
    {
        var cacheKey = $"order_{orderId}";
        _cache.Remove(cacheKey);
        _logger.LogInformation("Invalidated cache for order {OrderId}", orderId);
    }
}