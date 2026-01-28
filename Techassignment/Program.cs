
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Techassignment.Data;
using Techassignment.Middleware;
using Techassignment.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Techassignment.Authorization;

namespace Techassignment;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        // Configure JSON serialization
        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.Converters.Add(new DateTimeJsonConverter());
            });
            
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerServices();
        
        // Configure database
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));
        
        // Register services
        builder.Services.AddScoped<TreeService>();
        builder.Services.AddScoped<JournalService>();
        builder.Services.AddScoped<AuthService>();
        
        // Add JWT authentication
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"] 
                            ?? "ThisIsASecretKeyForTestingPurposes1234567890"))
                };
            });
            
        builder.Services.AddAuthorization();

        // Add custom authorization filter
        builder.Services.AddScoped<CustomAuthorizationFilter>();
        builder.Services.AddControllers(options =>
        {
            options.Filters.AddService<CustomAuthorizationFilter>();
        });

        var app = builder.Build();

        // Apply migrations at startup
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Database.Migrate();
        }

        // Configure the HTTP request pipeline
        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerMiddleware();
        }

        app.UseHttpsRedirection();
        
        // Enable request body to be read multiple times
        app.Use(async (context, next) =>
        {
            context.Request.EnableBuffering();
            await next();
        });

        app.UseAuthentication();
        app.UseAuthorization();
        
        // Add exception handling middleware
        app.UseExceptionHandling();

        app.MapControllers();

        app.Run();
    }
}
