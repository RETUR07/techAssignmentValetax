using System.ComponentModel.DataAnnotations;

namespace Techassignment.Models;

/// <summary>
/// Represents a journal entry info (without text)
/// </summary>
public class MJournalInfo
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    [Key]
    public long Id { get; set; }
    
    /// <summary>
    /// Event ID
    /// </summary>
    public long EventId { get; set; }
    
    /// <summary>
    /// Timestamp of the event
    /// </summary>
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Represents a journal entry with text
/// </summary>
public class MJournal : MJournalInfo
{
    /// <summary>
    /// Text content of the journal entry
    /// </summary>
    [Required]
    public string Text { get; set; } = string.Empty;
}

/// <summary>
/// Represents a detailed journal entry with all exception information
/// </summary>
public class ExceptionJournalDetail
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public long Id { get; set; }
    
    /// <summary>
    /// Unique event ID (timestamp-based)
    /// </summary>
    public long EventId { get; set; }
    
    /// <summary>
    /// Timestamp when the exception occurred
    /// </summary>
    public DateTime Timestamp { get; set; }
    
    /// <summary>
    /// Type/name of the exception
    /// </summary>
    public string ExceptionType { get; set; } = string.Empty;
    
    /// <summary>
    /// Exception message
    /// </summary>
    public string? Message { get; set; }
    
    /// <summary>
    /// Full stack trace of the exception
    /// </summary>
    public string? StackTrace { get; set; }
    
    /// <summary>
    /// Request path that caused the exception
    /// </summary>
    public string? RequestPath { get; set; }
    
    /// <summary>
    /// HTTP method
    /// </summary>
    public string? HttpMethod { get; set; }
    
    /// <summary>
    /// JSON representation of query/body parameters
    /// </summary>
    public string? RequestParameters { get; set; }
}

/// <summary>
/// Represents a journal entry in list with extended info
/// </summary>
public class MJournalInfoExtended
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public long Id { get; set; }
    
    /// <summary>
    /// Unique event ID (timestamp-based)
    /// </summary>
    public long EventId { get; set; }
    
    /// <summary>
    /// Timestamp when the exception occurred
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Type/name of the exception
    /// </summary>
    public string ExceptionType { get; set; } = string.Empty;
    
    /// <summary>
    /// Exception message (truncated if too long)
    /// </summary>
    public string? Message { get; set; }
    
    /// <summary>
    /// Request path that caused the exception
    /// </summary>
    public string? RequestPath { get; set; }
}

/// <summary>
/// Represents a range of journal entries with pagination
/// </summary>
public class MRange_MJournalInfo
{
    /// <summary>
    /// Number of items to skip
    /// </summary>
    public int Skip { get; set; }
    
    /// <summary>
    /// Total count of items
    /// </summary>
    public int Count { get; set; }
    
    /// <summary>
    /// List of journal entries with extended info
    /// </summary>
    public List<MJournalInfoExtended> Items { get; set; } = new();
}

/// <summary>
/// Filter for journal queries
/// </summary>
public class VJournalFilter
{
    /// <summary>
    /// Filter from this date/time
    /// </summary>
    public DateTime? From { get; set; }
    
    /// <summary>
    /// Filter until this date/time
    /// </summary>
    public DateTime? To { get; set; }
    
    /// <summary>
    /// Search text
    /// </summary>
    public string? Search { get; set; }
}