using CryptoAnalyticsApi.Models;

namespace CryptoAnalyticsApi.Repositories;

public interface ICryptoAnalyticsRepository
{
    Task<IEnumerable<CryptoAnalytics>> GetAllAsync();
    Task<CryptoAnalytics?> GetByIdAsync(int id);
    Task<CryptoAnalytics?> GetBySymbolAsync(string symbol);
    Task<CryptoAnalytics> AddAsync(CryptoAnalytics analytics);
    Task<AnalyticsReport?> AddReportAsync(int analyticsId, AnalyticsReport report);
    Task<CryptoAnalytics?> UpdateAsync(int id, CryptoAnalytics analytics);
}