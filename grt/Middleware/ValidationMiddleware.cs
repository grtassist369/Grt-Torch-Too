using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace GrtTorchBearer.API.Middleware
{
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
            if (context.Request.ContentLength.HasValue && context.Request.ContentLength.Value > 20 * 1024 * 1024)
            {
                _logger.LogWarning("Request content too large: {Length}", context.Request.ContentLength.Value);
                context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
                await context.Response.WriteAsJsonAsync(new { message = "Request content exceeds allowable limit" });
                return;
            }

            await _next(context);
        }
    }
}
