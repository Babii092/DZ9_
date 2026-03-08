using Microsoft.EntityFrameworkCore;
using CryptoAnalyticsApi.Models;

namespace CryptoAnalyticsApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<CryptoAnalytics> CryptoAnalytics => Set<CryptoAnalytics>();
    public DbSet<AnalyticsReport> AnalyticsReports => Set<AnalyticsReport>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CryptoAnalytics>()
            .HasMany(c => c.Reports)
            .WithOne(r => r.CryptoAnalytics)
            .HasForeignKey(r => r.CryptoAnalyticsId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}