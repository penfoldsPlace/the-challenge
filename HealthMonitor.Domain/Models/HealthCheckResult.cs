namespace HealthMonitor.Domain.Models;

public class HealthCheckResult
{
    public int Id { get; set; }
    public int MonitoredUrlId { get; set; }
    public DateTime CheckedAt { get; set; }
    public int HttpStatusCode { get; set; }
    public long ResponseTimeMs { get; set; }
    public bool IsHealthy { get; set; }
    public string? ErrorMessage { get; set; }
    
    public MonitoredUrl MonitoredUrl { get; set; } = null!;
}