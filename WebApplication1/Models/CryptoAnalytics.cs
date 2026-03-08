namespace CryptoAnalyticsApi.Models;

public class CryptoAnalytics
{
    public int Id { get; set; }
    public string CoinName { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public decimal CurrentPrice { get; set; }
    public decimal MarketCap { get; set; }
    public decimal Volume24h { get; set; }
    public decimal Change24hPercent { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<AnalyticsReport> Reports { get; set; } = new();
}