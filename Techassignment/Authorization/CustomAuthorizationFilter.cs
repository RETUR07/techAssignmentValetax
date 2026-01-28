using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Techassignment.Authorization;

/// <summary>
/// Custom authorization filter that returns proper error response
/// </summary>
public class CustomAuthorizationFilter : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // Check if endpoint has [Authorize] attribute
        var endpoint = context.HttpContext.GetEndpoint();
        if (endpoint?.Metadata?.GetMetadata<IAllowAnonymous>() != null)
        {
            return;
        }
        
        // Check if user is authenticated
        if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
        {
            var eventId = GenerateEventId();
            var response = new
            {
                type = "Unauthorized",
                id = eventId.ToString(),
                data = new { message = "Authentication required. Please obtain a token using /api.user.partner.rememberMe" }
            };
            
            context.HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.HttpContext.Response.ContentType = "application/json";
            context.HttpContext.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            })).GetAwaiter().GetResult();
            
            context.Result = new ContentResult
            {
                StatusCode = StatusCodes.Status401Unauthorized,
                Content = JsonSerializer.Serialize(response, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                })
            };
        }
    }
    
    private static long GenerateEventId()
    {
        var now = DateTime.UtcNow;
        var ticks = now.Ticks;
        var eventId = ticks & 0x7FFFFFFFFFFFFFFF;
        return eventId;
    }
}

/// <summary>
/// Extension methods for adding custom authorization
/// </summary>
public static class CustomAuthorizationExtensions
{
    /// <summary>
    /// Add custom authorization with proper error response
    /// </summary>
    public static IServiceCollection AddCustomAuthorization(this IServiceCollection services)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<CustomAuthorizationFilter>();
        });
        
        return services;
    }
}