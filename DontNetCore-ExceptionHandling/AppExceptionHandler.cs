using Microsoft.AspNetCore.Diagnostics;

namespace DontNetCore_ExceptionHandling
{
    public class AppExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<AppExceptionHandler> _logger;

        public AppExceptionHandler(ILogger<AppExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "Unhandled exception");

            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            var error = new
            {
                traceId = context.TraceIdentifier,
                message = "Something went wrong",
                details = exception.Message
            };

            await context.Response.WriteAsJsonAsync(error, cancellationToken);
            return true; // handled
        }
    }
}
