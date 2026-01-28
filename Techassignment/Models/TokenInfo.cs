using System.ComponentModel.DataAnnotations;

namespace Techassignment.Models;

/// <summary>
/// Represents authentication token information
/// </summary>
public class TokenInfo
{
    /// <summary>
    /// Authentication token
    /// </summary>
    [Required]
    public string Token { get; set; } = string.Empty;
}