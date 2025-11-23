using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace school.Controllers.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly ILogger<RequestLoggingMiddleware> _logger;
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(ILogger<RequestLoggingMiddleware> logger, RequestDelegate next)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }catch(Exception ex)
            {
                _logger.LogError(ex, "Unhandled Exception");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(new {error ="Unhandled error ocuured"})
        
            }
        }
    }
}