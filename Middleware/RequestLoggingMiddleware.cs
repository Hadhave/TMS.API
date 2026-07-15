using System.Diagnostics;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;


    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }


    public async Task InvokeAsync(HttpContext context)
    {
        // Generate correlation ID
        var correlationId = Guid.NewGuid()
            .ToString("N")[..8];


        // Add correlation ID before response starts
        context.Response.Headers["X-Correlation-Id"] = correlationId;


        // Start timer
        var stopwatch = Stopwatch.StartNew();


        // Log request start
        _logger.LogInformation(
            "Request started: {Method} {Path} CorrelationId={CorrelationId}",
            context.Request.Method,
            context.Request.Path,
            correlationId);


        // Continue through pipeline
        await _next(context);


        // Stop timer
        stopwatch.Stop();


        // Log request finish
        _logger.LogInformation(
            "Request finished: StatusCode={StatusCode} ElapsedMs={ElapsedMs} CorrelationId={CorrelationId}",
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds,
            correlationId);
    }
}