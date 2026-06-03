using System.Diagnostics;
using HealthMonitor.Domain.Models;

namespace HealthMonitor.Business.Services;

public class HealthCheckService(IHttpClientFactory httpClientFactory, ILogger<HealthCheckService> logger)
{
    private const string HealthCheckClientName = "HealthCheckClient";
    private const int FailedStatusCode = 0;
    private const int MinSuccessfulStatusCode = 200;
    private const int MaxSuccessfulStatusCodeExclusive = 400;

    public async Task<HealthCheckResult> CheckUrlAsync(MonitoredUrl monitoredUrl)
    {
        using var client = httpClientFactory.CreateClient(HealthCheckClientName);
        var stopwatch = Stopwatch.StartNew();
        var statusCode = FailedStatusCode;

        try
        {
            var response = await client.GetAsync(monitoredUrl.Url);
            statusCode = (int)response.StatusCode;
            var isHealthy = IsSuccessfulStatusCode(statusCode);

            logger.LogInformation(
                "Checked {Name} ({Url}) — {StatusCode} in {ElapsedMilliseconds}ms",
                monitoredUrl.Name,
                monitoredUrl.Url,
                statusCode,
                stopwatch.ElapsedMilliseconds);

            return CreateHealthCheckResult(monitoredUrl, statusCode, stopwatch.ElapsedMilliseconds, isHealthy);
        }
        catch (TaskCanceledException)
        {
            logger.LogWarning(
                "Timeout checking {Name} ({Url})",
                monitoredUrl.Name,
                monitoredUrl.Url);

            return CreateHealthCheckResult(monitoredUrl, stopwatch.ElapsedMilliseconds, statusCode, false, "Request timed out")
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(
                ex,
                "Request failed for {Name} ({Url})",
                monitoredUrl.Name,
                monitoredUrl.Url);

            return CreateHealthCheckResult(monitoredUrl, stopwatch.ElapsedMilliseconds, statusCode, false, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Unexpected error checking {Name} ({Url})",
                monitoredUrl.Name,
                monitoredUrl.Url);

            return CreateHealthCheckResult(monitoredUrl, stopwatch.ElapsedMilliseconds, statusCode, false, $"Unexpected error: {ex.Message}");
        }
        finally
        {
            stopwatch.Stop();
        }
    }

    private static bool IsSuccessfulStatusCode(int statusCode)
    {
        return statusCode >= MinSuccessfulStatusCode && statusCode < MaxSuccessfulStatusCodeExclusive;
    }
    
    private static HealthCheckResult CreateHealthCheckResult(
        MonitoredUrl monitoredUrl,
        int statusCode,
        long responseTimeMs,
        bool isHealthy,
        string? errorMessage = null)
    {
        return new HealthCheckResult
        {
            MonitoredUrlId = monitoredUrl.Id,
            CheckedAt = DateTime.UtcNow,
            HttpStatusCode = statusCode,
            ResponseTimeMs = responseTimeMs,
            IsHealthy = isHealthy,
            ErrorMessage = !isHealthy ? errorMessage : null
        };
    }
}