using CryptoAnalyticsApi.DTOs;
using CryptoAnalyticsApi.Models;

namespace CryptoAnalyticsApi.Services;

public interface IAnalyticsService
{
    Task<IEnumerable<CryptoAnalytics>> GetAllAsync();
    Task<CryptoAnalytics?> GetByIdAsync(int id);
    Task<CryptoAnalytics?> GetBySymbolAsync(string symbol);
    Task<CryptoAnalytics> AddAnalyticsAsync(CreateCryptoAnalyticsDto dto);
    Task<AnalyticsReport?> AddReportAsync(int analyticsId, CreateAnalyticsReportDto dto);
    Task<CryptoAnalytics?> UpdateAnalyticsAsync(int id, UpdateCryptoAnalyticsDto dto);
}