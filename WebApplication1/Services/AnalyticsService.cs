using CryptoAnalyticsApi.DTOs;
using CryptoAnalyticsApi.Helpers;
using CryptoAnalyticsApi.Models;
using CryptoAnalyticsApi.Repositories;
using Microsoft.Extensions.Caching.Distributed;

namespace CryptoAnalyticsApi.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly ICryptoAnalyticsRepository _repository;
    private readonly IDistributedCache _cache;

    public AnalyticsService(ICryptoAnalyticsRepository repository, IDistributedCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<IEnumerable<CryptoAnalytics>> GetAllAsync()
    {
        const string cacheKey = "analytics_all";

        var cachedData = await _cache.GetRecordAsync<List<CryptoAnalytics>>(cacheKey);
        if (cachedData is not null)
            return cachedData;

        var analytics = (await _repository.GetAllAsync()).ToList();

        await _cache.SetRecordAsync(
            cacheKey,
            analytics,
            TimeSpan.FromMinutes(10));

        return analytics;
    }

    public async Task<CryptoAnalytics?> GetByIdAsync(int id)
    {
        var cacheKey = $"analytics_id_{id}";

        var cachedData = await _cache.GetRecordAsync<CryptoAnalytics>(cacheKey);
        if (cachedData is not null)
            return cachedData;

        var analytics = await _repository.GetByIdAsync(id);

        if (analytics is not null)
        {
            await _cache.SetRecordAsync(
                cacheKey,
                analytics,
                TimeSpan.FromMinutes(10));
        }

        return analytics;
    }

    public async Task<CryptoAnalytics?> GetBySymbolAsync(string symbol)
    {
        var cacheKey = $"analytics_symbol_{symbol.ToLower()}";

        var cachedData = await _cache.GetRecordAsync<CryptoAnalytics>(cacheKey);
        if (cachedData is not null)
            return cachedData;

        var analytics = await _repository.GetBySymbolAsync(symbol);

        if (analytics is not null)
        {
            await _cache.SetRecordAsync(
                cacheKey,
                analytics,
                TimeSpan.FromMinutes(10));
        }

        return analytics;
    }

    public async Task<CryptoAnalytics> AddAnalyticsAsync(CreateCryptoAnalyticsDto dto)
    {
        var analytics = new CryptoAnalytics
        {
            CoinName = dto.CoinName,
            Symbol = dto.Symbol,
            CurrentPrice = dto.CurrentPrice,
            MarketCap = dto.MarketCap,
            Volume24h = dto.Volume24h,
            Change24hPercent = dto.Change24hPercent,
            UpdatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(analytics);

        await _cache.RemoveAsync("analytics_all");

        return created;
    }

    public async Task<AnalyticsReport?> AddReportAsync(int analyticsId, CreateAnalyticsReportDto dto)
    {
        var report = new AnalyticsReport
        {
            Title = dto.Title,
            Content = dto.Content,
            CreatedAt = DateTime.UtcNow
        };

        var createdReport = await _repository.AddReportAsync(analyticsId, report);

        await _cache.RemoveAsync("analytics_all");
        await _cache.RemoveAsync($"analytics_id_{analyticsId}");

        return createdReport;
    }

    public async Task<CryptoAnalytics?> UpdateAnalyticsAsync(int id, UpdateCryptoAnalyticsDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
            return null;

        var oldSymbol = existing.Symbol;

        var analytics = new CryptoAnalytics
        {
            CoinName = dto.CoinName,
            Symbol = dto.Symbol,
            CurrentPrice = dto.CurrentPrice,
            MarketCap = dto.MarketCap,
            Volume24h = dto.Volume24h,
            Change24hPercent = dto.Change24hPercent
        };

        var updated = await _repository.UpdateAsync(id, analytics);

        await _cache.RemoveAsync("analytics_all");
        await _cache.RemoveAsync($"analytics_id_{id}");
        await _cache.RemoveAsync($"analytics_symbol_{oldSymbol.ToLower()}");
        await _cache.RemoveAsync($"analytics_symbol_{dto.Symbol.ToLower()}");

        return updated;
    }
}