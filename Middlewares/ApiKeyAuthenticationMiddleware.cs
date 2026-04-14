using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace AIAgentApi.Middlewares
{
    public class ApiKeyAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _apiKeyHeaderName;
        private readonly string _validApiKey;

        public ApiKeyAuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _apiKeyHeaderName = configuration["ApiKeySettings:HeaderName"] ?? "X-API-Key";
            _validApiKey = configuration["ApiKeySettings:Key"] ?? "dev-key-change-in-production";
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip auth for Swagger in development
            if (context.Request.Path.StartsWithSegments("/swagger") ||
                context.Request.Path.StartsWithSegments("/api-docs"))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(_apiKeyHeaderName, out var extractedKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Missing API key",
                    message = $"Provide API key via header: {_apiKeyHeaderName}"
                });
                return;
            }

            if (!string.Equals(extractedKey, _validApiKey))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Invalid API key",
                    message = "The provided API key is not valid"
                });
                return;
            }

            await _next(context);
        }
    }
}
