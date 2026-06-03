using HealthMonitor.Api.Data;
using HealthMonitor.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealthMonitor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UrlsController(AppDbContext db) : ControllerBase
{
    // GET /api/urls
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var urls = await _db.MonitoredUrls
            .Where(u => u.IsActive)
            .Select(u => new MonitoredUrlDto(u.Id, u.Name, u.Url, u.IsActive, u.CreatedAt))
            .ToListAsync();

        return Ok(urls);
    }

    // POST /api/urls
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUrlRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Url))
            return BadRequest("Name and URL are required.");

        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
            return BadRequest("URL is not a valid absolute URI.");

        var entity = new MonitoredUrl
        {
            Name = request.Name,
            Url  = request.Url
        };

        _db.MonitoredUrls.Add(entity);
        await _db.SaveChangesAsync();

        var monitoredUrl = new MonitoredUrl(entity.Id, entity.Name, entity.Url, entity.IsActive, entity.CreatedAt);
        return CreatedAtAction(nameof(GetAll), new { id = entity.Id }, monitoredUrl);
    }

    // DELETE /api/urls/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.MonitoredUrls.FindAsync(id);

        if (entity is null)
            return NotFound();

        // Soft delete — keeps history intact rather than cascading
        entity.IsActive = false;
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // GET /api/urls/{id}/history?page=1&pageSize=20
    [HttpGet("{id}/history")]
    public async Task<IActionResult> GetHistory(int id, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var urlExists = await _db.MonitoredUrls.AnyAsync(u => u.Id == id);
        if (!urlExists)
            return NotFound();

        var results = await _db.HealthCheckResults
            .Where(r => r.MonitoredUrlId == id)
            .OrderByDescending(r => r.CheckedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new HealthCheckResultDto(
                r.Id,
                r.CheckedAt,
                r.HttpStatusCode,
                r.ResponseTimeMs,
                r.IsHealthy,
                r.ErrorMessage
            ))
            .ToListAsync();

        return Ok(results);
    }
}

