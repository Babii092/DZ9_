namespace CryptoAnalyticsApi.DTOs;

public class CreateCryptoAnalyticsDto
{
    public string CoinName { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public decimal CurrentPrice { get; set; }
    public decimal MarketCap { get; set; }
    public decimal Volume24h { get; set; }
    public decimal Change24hPercent { get; set; }
}