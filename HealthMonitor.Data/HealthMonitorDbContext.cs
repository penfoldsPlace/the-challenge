using HealthMonitor.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HealthMonitor.Data;

public class HealthMonitorDbContext : DbContext
{
    public HealthMonitorDbContext(DbContextOptions<HealthMonitorDbContext> options) : base (options) { }

    public DbSet<MonitoredUrl> MonitoredUrls => Set<MonitoredUrl>();
    public DbSet<HealthCheckResult> HealthCheckResults => Set<HealthCheckResult>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Explicitly define the foreign key relationship
        modelBuilder.Entity<HealthCheckResult>()
            .HasOne(h => h.MonitoredUrl)
            .WithMany(u => u.HealthCheckResults)
            .HasForeignKey(h => h.MonitoredUrlId)
            .OnDelete(DeleteBehavior.Cascade); // deleting a URL removes its history too

        // Seed a couple of URLs so you have data immediately on first run
        modelBuilder.Entity<MonitoredUrl>().HasData(
            new MonitoredUrl { Id = 1, Name = "Google", Url = "https://www.google.com" },
            new MonitoredUrl { Id = 2, Name = "GitHub", Url = "https://www.github.com" }
        );
    }
}