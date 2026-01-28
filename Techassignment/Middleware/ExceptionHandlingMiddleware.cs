using System.Text.Json;
using Techassignment.Exceptions;
using Techassignment.Models;

namespace Techassignment.Middleware;

/// <summary>
/// Middleware for handling exceptions and storing them in the journal
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var journalService = context.RequestServices.GetRequiredService<Services.JournalService>();
            await HandleExceptionAsync(context, ex, journalService);
        }
    }
    
    private async Task HandleExceptionAsync(HttpContext context, Exception exception, Services.JournalService journalService)
    {
        // Generate event ID
        var eventId = GenerateEventId();
        
        // Capture request details
        var requestParams = await CaptureRequestParametersAsync(context);
        
        // Create journal entry
        var journalEntry = new ExceptionJournal
        {
            EventId = eventId,
            Timestamp = DateTime.UtcNow,
            ExceptionType = exception.GetType().Name,
            Message = exception.Message,
            StackTrace = exception.StackTrace,
            RequestParameters = requestParams,
            RequestPath = context.Request.Path,
            HttpMethod = context.Request.Method
        };
        
        // Store in journal (fire and forget to not block the response)
        _ = journalService.CreateAsync(journalEntry);
        
        // Determine response based on exception type
        object response;
        int statusCode;
        
        if (exception is SecureException secureEx)
        {
            statusCode = 500;
            response = new
            {
                type = "Secure",
                id = eventId.ToString(),
                data = new { message = secureEx.Message }
            };
        }
        else
        {
            statusCode = 500;
            _logger.LogError(exception, "Unhandled exception occurred. Event ID: {EventId}", eventId);
            response = new
            {
                type = "Exception",
                id = eventId.ToString(),
                data = new { message = $"Internal server error ID = {eventId}" }
            };
        }
        
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        
        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
    }
    
    private static long GenerateEventId()
    {
        var now = DateTime.UtcNow;
        var ticks = now.Ticks;
        var eventId = ticks & 0x7FFFFFFFFFFFFFFF;
        return eventId;
    }
    
    private static async Task<string?> CaptureRequestParametersAsync(HttpContext context)
    {
        try
        {
            var parameters = new Dictionary<string, object>();
            
            // Capture query string
            var query = context.Request.Query;
            if (query.Count > 0)
            {
                foreach (var key in query.Keys)
                {
                    parameters[key] = query[key].ToString();
                }
            }
            
            // Capture body if present
            context.Request.Body.Position = 0;
            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
            
            if (!string.IsNullOrEmpty(body) && body != "null")
            {
                try
                {
                    var bodyObj = JsonSerializer.Deserialize<Dictionary<string, object>>(body);
                    if (bodyObj != null)
                    {
                        foreach (var kvp in bodyObj)
                        {
                            parameters[kvp.Key] = kvp.Value?.ToString() ?? "";
                        }
                    }
                }
                catch
                {
                    parameters["body"] = body;
                }
            }
            
            return parameters.Count > 0 ? JsonSerializer.Serialize(parameters) : null;
        }
        catch
        {
            return null;
        }
    }
}

/// <summary>
/// Extension methods for adding the exception handling middleware
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}