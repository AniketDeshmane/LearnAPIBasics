using System.Collections.Concurrent;
using System.Net;
using LearnAPIBasics.Models;
using System.Text.Json;

namespace LearnAPIBasics.Middleware;

/// <summary>
/// Simple rate limiting middleware.
/// Limits the number of requests per IP address within a time window.
/// </summary>
public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitingMiddleware> _logger;
    private readonly ConcurrentDictionary<string, RateLimitInfo> _requestCounts = new();
    private readonly int _maxRequests;
    private readonly TimeSpan _timeWindow;

    public RateLimitingMiddleware(
        RequestDelegate next,
        ILogger<RateLimitingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        _maxRequests = 100; // Configurable via options pattern in production
        _timeWindow = TimeSpan.FromMinutes(1);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip rate limiting for certain paths (e.g., health checks, Swagger)
        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (path.Contains("/swagger") || path.Contains("/health"))
        {
            await _next(context);
            return;
        }

        var clientIp = GetClientIp(context);
        var key = $"{clientIp}:{path}";

        var now = DateTime.UtcNow;
        var rateLimitInfo = _requestCounts.GetOrAdd(key, _ => new RateLimitInfo { ResetTime = now.Add(_timeWindow) });

        // Check if time window has expired
        if (now > rateLimitInfo.ResetTime)
        {
            rateLimitInfo.Count = 0;
            rateLimitInfo.ResetTime = now.Add(_timeWindow);
        }

        // Increment request count
        rateLimitInfo.Count++;

        // Check if rate limit exceeded
        if (rateLimitInfo.Count > _maxRequests)
        {
            _logger.LogWarning("Rate limit exceeded for IP {ClientIp} on path {Path}", clientIp, path);
            
            context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
            context.Response.ContentType = "application/json";
            context.Response.Headers.Append("Retry-After", ((int)(rateLimitInfo.ResetTime - now).TotalSeconds).ToString());
            context.Response.Headers.Append("X-RateLimit-Limit", _maxRequests.ToString());
            context.Response.Headers.Append("X-RateLimit-Remaining", "0");
            context.Response.Headers.Append("X-RateLimit-Reset", rateLimitInfo.ResetTime.ToString("R"));

            var response = ApiResponse<object>.ErrorResponse(
                "Rate limit exceeded. Please try again later.",
                new List<string> { $"Maximum {_maxRequests} requests per {_timeWindow.TotalMinutes} minute(s)" });

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var json = JsonSerializer.Serialize(response, options);
            await context.Response.WriteAsync(json);
            return;
        }

        // Add rate limit headers
        context.Response.Headers.Append("X-RateLimit-Limit", _maxRequests.ToString());
        context.Response.Headers.Append("X-RateLimit-Remaining", (_maxRequests - rateLimitInfo.Count).ToString());
        context.Response.Headers.Append("X-RateLimit-Reset", rateLimitInfo.ResetTime.ToString("R"));

        await _next(context);
    }

    private static string GetClientIp(HttpContext context)
    {
        // Try to get IP from X-Forwarded-For header (for proxies/load balancers)
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            return forwardedFor.Split(',')[0].Trim();
        }

        // Fall back to remote IP address
        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }

    private class RateLimitInfo
    {
        public int Count { get; set; }
        public DateTime ResetTime { get; set; }
    }
}
