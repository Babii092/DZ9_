using Microsoft.EntityFrameworkCore;
using CryptoAnalyticsApi.Data;
using CryptoAnalyticsApi.Models;

namespace CryptoAnalyticsApi.Repositories;

public class CryptoAnalyticsRepository : ICryptoAnalyticsRepository
{
    private readonly AppDbContext _context;

    public CryptoAnalyticsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CryptoAnalytics>> GetAllAsync()
    {
        return await _context.CryptoAnalytics
            .Include(c => c.Reports)
            .ToListAsync();
    }

    public async Task<CryptoAnalytics?> GetByIdAsync(int id)
    {
        return await _context.CryptoAnalytics
            .Include(c => c.Reports)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<CryptoAnalytics?> GetBySymbolAsync(string symbol)
    {
        return await _context.CryptoAnalytics
            .Include(c => c.Reports)
            .FirstOrDefaultAsync(c => c.Symbol.ToLower() == symbol.ToLower());
    }

    public async Task<CryptoAnalytics> AddAsync(CryptoAnalytics analytics)
    {
        _context.CryptoAnalytics.Add(analytics);
        await _context.SaveChangesAsync();
        return analytics;
    }

    public async Task<AnalyticsReport?> AddReportAsync(int analyticsId, AnalyticsReport report)
    {
        var analytics = await _context.CryptoAnalytics.FindAsync(analyticsId);

        if (analytics == null)
            return null;

        report.CryptoAnalyticsId = analyticsId;
        _context.AnalyticsReports.Add(report);
        await _context.SaveChangesAsync();

        return report;
    }

    public async Task<CryptoAnalytics?> UpdateAsync(int id, CryptoAnalytics analytics)
    {
        var existing = await _context.CryptoAnalytics.FindAsync(id);

        if (existing == null)
            return null;

        existing.CoinName = analytics.CoinName;
        existing.Symbol = analytics.Symbol;
        existing.CurrentPrice = analytics.CurrentPrice;
        existing.MarketCap = analytics.MarketCap;
        existing.Volume24h = analytics.Volume24h;
        existing.Change24hPercent = analytics.Change24hPercent;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }
}