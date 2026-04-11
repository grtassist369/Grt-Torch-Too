using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.API.Middleware
{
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
            var userId = context.User?.FindFirst("UserId")?.Value;
            var endpoint = context.Request.Path;
            _logger.LogInformation("Journey tracking: user={UserId} path={Path}", userId ?? "anonymous", endpoint);

            await _next(context);
        }
    }
}
