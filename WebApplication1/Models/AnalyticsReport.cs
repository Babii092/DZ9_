namespace CryptoAnalyticsApi.Models;

public class AnalyticsReport
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public int CryptoAnalyticsId { get; set; }
    public CryptoAnalytics? CryptoAnalytics { get; set; }
}