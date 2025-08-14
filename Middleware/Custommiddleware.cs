// MyCustomMiddleware.cs
using System.Diagnostics;

namespace ThirdTask.Middleware
{
    public class MyCustomMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<MyCustomMiddleware> _logger;

        // Constructor 
        public MyCustomMiddleware(RequestDelegate next, ILogger<MyCustomMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // Main middleware logic
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation($"[Middleware] Incoming request: {context.Request.Method} {context.Request.Path}");

            await _next(context); //  next middleware

            stopwatch.Stop();
            _logger.LogInformation($"[Middleware] Response completed in {stopwatch.ElapsedMilliseconds} ms");
        }
    }

    // Extension method to make middleware registration cleaner
    public static class MyCustomMiddlewareExtensions
    {
        public static IApplicationBuilder UseMyCustomMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<MyCustomMiddleware>();
        }
    }
}
