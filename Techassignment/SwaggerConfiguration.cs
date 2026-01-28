using Microsoft.OpenApi.Models;

namespace Techassignment;

/// <summary>
/// Swagger configuration
/// </summary>
public static class SwaggerConfiguration
{
    /// <summary>
    /// Add Swagger services
    /// </summary>
    public static IServiceCollection AddSwaggerServices(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Swagger",
                Version = "0.0.1"
            });
            
            // Define tags
            options.TagActionsBy(api => api.ActionDescriptor.RouteValues["controller"] switch
            {
                "Journal" => new List<string> { "user.journal" },
                "Partner" => new List<string> { "user.partner" },
                "Tree" => new List<string> { "user.tree" },
                "TreeNode" => new List<string> { "user.tree.node" },
                _ => new List<string> { api.ActionDescriptor.RouteValues["controller"] ?? "default" }
            });
            
            // Include all APIs
            options.DocInclusionPredicate((docName, apiDesc) => true);
            
            // Add JWT Authentication to Swagger
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. Enter your token in the text input below.",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });
            
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
        
        return services;
    }
    
    /// <summary>
    /// Use Swagger middleware
    /// </summary>
    public static IApplicationBuilder UseSwaggerMiddleware(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Swagger 0.0.1");
            c.RoutePrefix = string.Empty;
            
            // Enable OAuth2 authorization
            c.OAuthClientId("swagger");
            c.OAuthClientSecret("swagger_secret");
            c.OAuthRealm("swagger");
            c.OAuthAppName("Swagger API");
        });
        return app;
    }
}