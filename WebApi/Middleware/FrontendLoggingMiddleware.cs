namespace Api.Middleware
{
    public class FrontendLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;

        public FrontendLoggingMiddleware(RequestDelegate next, ILogger<FrontendLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Request.Headers.TryGetValue("Origin", out var origin);

            var originValue = string.IsNullOrWhiteSpace(origin)
                ? "No Origin Header"
                : origin.ToString();

            _logger.LogInformation(
                "Method: {Method} | Origin: {Origin} | Path: {Path}",
                context.Request.Method,
                originValue,
                context.Request.Path
            );

            await _next(context);
        }

        /*public async Task InvokeAsync(HttpContext context)
        {
            // Log de peticiones desde frontend
            context.Request.Headers.TryGetValue("Origin", out var origin);
            _logger.LogInformation("Request from origin: {Origin}, Path: {Path}",
                origin, context.Request.Path);

            await _next(context);
        }*/
    }
}
