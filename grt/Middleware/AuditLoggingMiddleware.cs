using GrtTorchBearer.Core.DTOs;
using GrtTorchBearer.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.API.Middleware
{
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
            var userId = context.User?.FindFirst("UserId")?.Value ?? "Anonymous";
            var endpoint = context.Request.Path;
            var method = context.Request.Method;
            var ipAddress = context.Connection.RemoteIpAddress?.ToString();
            var userAgent = context.Request.Headers.UserAgent.ToString();

            await _next(context);

            var auditEvent = new AuditEventDto
            {
                UserId = userId,
                EventType = "API_REQUEST",
                EntityType = "HttpRequest",
                EntityId = endpoint,
                Action = method,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                AdditionalData = new Dictionary<string, object>
                {
                    { "StatusCode", context.Response.StatusCode },
                    { "Endpoint", endpoint },
                    { "Timestamp", DateTime.UtcNow }
                }
            };

            await auditService.LogAuditEventAsync(auditEvent);
            _logger.LogInformation("Audit event logged for {UserId} {Method} {Endpoint}", userId, method, endpoint);
        }
    }
}
