using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using GrtTorchBearer.Core.Services.Interfaces;

namespace GrtTorchBearer.API.Middleware;

/// <summary>
/// Middleware for comprehensive audit logging of all requests
/// </summary>
public class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditLoggingMiddleware> _logger;

    public AuditLoggingMiddleware(RequestDelegate next, ILogger<AuditLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IAuditService auditService)
    {
        try
        {
            var userId = context.User?.FindFirst("sub")?.Value;
            var endpoint = context.Request.Path;
            var method = context.Request.Method;
            var ipAddress = context.Connection.RemoteIpAddress?.ToString();
            var userAgent = context.Request.Headers.UserAgent.ToString();

            // Store original body to read it later if needed
            var originalBodyStream = context.Response.Body;
            using (var responseBody = new MemoryStream())
            {
                context.Response.Body = responseBody;

                await _next(context);

                var statusCode = context.Response.StatusCode;

                // Log audit event
                var auditEvent = new AuditEventDto
                {
                    UserId = userId ?? "Anonymous",
                    EventType = "API_REQUEST",
                    EntityType = "HTTP_REQUEST",
                    EntityId = endpoint.Value,
                    Action = method,
                    IpAddress = ipAddress,
                    UserAgent = userAgent,
                    AdditionalData = new Dictionary<string, object>
                    {
                        { "StatusCode", statusCode },
                        { "Endpoint", endpoint.Value },
                        { "Method", method },
                        { "Timestamp", DateTime.UtcNow }
                    }
                };

                await auditService.LogAuditEventAsync(auditEvent);

                _logger.LogInformation($"Audit: {method} {endpoint} - Status: {statusCode} - User: {userId}");

                // Copy response back to original stream
                await responseBody.CopyToAsync(originalBodyStream);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error in Audit Logging Middleware: {ex.Message}");
            throw;
        }
    }
}
