using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace GrtTorchBearer.API.Middleware;

/// <summary>
/// Middleware for tracking user journey through the application
/// </summary>
public class JourneyTrackingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JourneyTrackingMiddleware> _logger;

    public JourneyTrackingMiddleware(RequestDelegate next, ILogger<JourneyTrackingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            var userId = context.User?.FindFirst("sub")?.Value;
            var endpoint = context.Request.Path;
            var method = context.Request.Method;

            _logger.LogInformation($"Journey Track - User: {userId}, Endpoint: {endpoint}, Method: {method}");

            // Store journey metadata in HttpContext
            context.Items["UserId"] = userId;
            context.Items["Endpoint"] = endpoint;
            context.Items["JourneyStartTime"] = DateTime.UtcNow;

            // Call next middleware
            await _next(context);

            // Log journey completion
            if (context.Items.TryGetValue("JourneyStartTime", out var startTimeObj) && startTimeObj is DateTime startTime)
            {
                var duration = DateTime.UtcNow - startTime;
                _logger.LogInformation($"Journey Completed - Duration: {duration.TotalMilliseconds}ms, StatusCode: {context.Response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error in Journey Tracking Middleware: {ex.Message}");
            throw;
        }
    }
}
