using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Techassignment.Data;
using Techassignment.Models;

namespace Techassignment.Services;

/// <summary>
/// Service for authentication operations
/// </summary>
public class AuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    
    public AuthService(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }
    
    /// <summary>
    /// Generates a JWT token for the given code
    /// </summary>
    public TokenInfo RememberMe(string code)
    {
        // In a real application, you would:
        // 1. Validate the code against your user database
        // 2. Get or create a user record
        // 3. Generate a JWT token
        
        // For this implementation, we simply generate a token based on the code
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "ThisIsASecretKeyForTestingPurposes1234567890");
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, code),
                new Claim(ClaimTypes.NameIdentifier, code)
            }),
            Expires = DateTime.UtcNow.AddHours(24),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };
        
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);
        
        return new TokenInfo { Token = tokenString };
    }
}