using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace GrtTorchBearer.API.Middleware;

/// <summary>
/// Middleware for validating all incoming requests
/// </summary>
public class ValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ValidationMiddleware> _logger;

    public ValidationMiddleware(RequestDelegate next, ILogger<ValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Validate required headers
            var hasContentType = context.Request.ContentType != null;
            var hasAuthHeader = context.User?.Identity?.IsAuthenticated ?? false;

            // Skip validation for public endpoints
            var isPublicEndpoint = IsPublicEndpoint(context.Request.Path);

            if (!isPublicEndpoint && !hasAuthHeader)
            {
                _logger.LogWarning($"Unauthorized request to {context.Request.Path}");
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { message = "Unauthorized" });
                return;
            }

            // Validate request size (max 10MB)
            var maxContentLength = 10 * 1024 * 1024; // 10 MB
            if (context.Request.ContentLength > maxContentLength)
            {
                _logger.LogWarning($"Request content exceeds maximum allowed size");
                context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
                await context.Response.WriteAsJsonAsync(new { message = "Request content too large" });
                return;
            }

            _logger.LogInformation($"Validation passed for {context.Request.Path}");
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error in Validation Middleware: {ex.Message}");
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { message = "Validation error occurred" });
            throw;
        }
    }

    private bool IsPublicEndpoint(PathString path)
    {
        var publicEndpoints = new[] { "/health", "/api/auth/login", "/api/auth/register", "/api/market/search" };
        return publicEndpoints.Any(endpoint => path.StartsWithSegments(endpoint));
    }
}
