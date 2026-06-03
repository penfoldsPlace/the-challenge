namespace HealthMonitor.Domain.Models;

public class MonitoredUrl
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Url { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<HealthCheckResult> HealthCheckResults { get; set; } = new List<HealthCheckResult>();
}