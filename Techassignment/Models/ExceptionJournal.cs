using System.ComponentModel.DataAnnotations;

namespace Techassignment.Models;

/// <summary>
/// Represents an exception journal entry
/// </summary>
public class ExceptionJournal
{
    /// <summary>
    /// Primary key ID
    /// </summary>
    [Key]
    public long Id { get; set; }
    
    /// <summary>
    /// Unique event ID (timestamp-based for uniqueness)
    /// </summary>
    public long EventId { get; set; }
    
    /// <summary>
    /// Timestamp when the exception occurred
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Type/name of the exception
    /// </summary>
    [Required]
    [MaxLength(256)]
    public string ExceptionType { get; set; } = string.Empty;
    
    /// <summary>
    /// Exception message
    /// </summary>
    [MaxLength(4000)]
    public string? Message { get; set; }
    
    /// <summary>
    /// Full stack trace of the exception
    /// </summary>
    public string? StackTrace { get; set; }
    
    /// <summary>
    /// JSON representation of query/body parameters
    /// </summary>
    [MaxLength(8000)]
    public string? RequestParameters { get; set; }
    
    /// <summary>
    /// Request path that caused the exception
    /// </summary>
    [MaxLength(512)]
    public string? RequestPath { get; set; }
    
    /// <summary>
    /// HTTP method
    /// </summary>
    [MaxLength(16)]
    public string? HttpMethod { get; set; }
}