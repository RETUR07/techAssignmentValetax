using Microsoft.EntityFrameworkCore;
using Techassignment.Data;
using Techassignment.Models;

namespace Techassignment.Services;

/// <summary>
/// Service for journal operations
/// </summary>
public class JournalService
{
    private readonly AppDbContext _context;
    
    public JournalService(AppDbContext context)
    {
        _context = context;
    }
    
    /// <summary>
    /// Gets journal entries with pagination
    /// </summary>
    public async Task<MRange_MJournalInfo> GetRangeAsync(int skip, int take, VJournalFilter? filter)
    {
        var query = _context.ExceptionJournals.AsQueryable();
        
        if (filter != null)
        {
            if (filter.From.HasValue)
            {
                query = query.Where(j => j.Timestamp >= filter.From.Value);
            }
            
            if (filter.To.HasValue)
            {
                query = query.Where(j => j.Timestamp <= filter.To.Value);
            }
            
            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(j => 
                    (j.Message != null && j.Message.Contains(filter.Search)) ||
                    j.ExceptionType.Contains(filter.Search) ||
                    (j.StackTrace != null && j.StackTrace.Contains(filter.Search)));
            }
        }
        
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(j => j.Timestamp)
            .Skip(skip)
            .Take(take)
            .ToListAsync();
            
        return new MRange_MJournalInfo
        {
            Skip = skip,
            Count = totalCount,
            Items = items.Select(j => new MJournalInfoExtended
            {
                Id = j.Id,
                EventId = j.EventId,
                CreatedAt = j.Timestamp,
                ExceptionType = j.ExceptionType,
                Message = j.Message,
                RequestPath = j.RequestPath
            }).ToList()
        };
    }
    
    /// <summary>
    /// Gets a single journal entry by ID
    /// </summary>
    public async Task<MJournal?> GetSingleAsync(long id)
    {
        var journal = await _context.ExceptionJournals.FindAsync(id);
        
        if (journal == null)
        {
            return null;
        }
        
        return new MJournal
        {
            Id = journal.Id,
            EventId = journal.EventId,
            CreatedAt = journal.Timestamp,
            Text = journal.Message ?? string.Empty
        };
    }
    
    /// <summary>
    /// Gets a detailed journal entry by ID (includes all exception info)
    /// </summary>
    public async Task<ExceptionJournalDetail?> GetSingleDetailAsync(long id)
    {
        var journal = await _context.ExceptionJournals.FindAsync(id);
        
        if (journal == null)
        {
            return null;
        }
        
        return new ExceptionJournalDetail
        {
            Id = journal.Id,
            EventId = journal.EventId,
            Timestamp = journal.Timestamp,
            ExceptionType = journal.ExceptionType,
            Message = journal.Message,
            StackTrace = journal.StackTrace,
            RequestPath = journal.RequestPath,
            HttpMethod = journal.HttpMethod,
            RequestParameters = journal.RequestParameters
        };
    }
    
    /// <summary>
    /// Creates a new journal entry
    /// </summary>
    public async Task<long> CreateAsync(ExceptionJournal entry)
    {
        // Generate unique event ID based on timestamp
        entry.EventId = GenerateEventId();
        entry.Timestamp = DateTime.UtcNow;
        
        _context.ExceptionJournals.Add(entry);
        await _context.SaveChangesAsync();
        
        return entry.EventId;
    }
    
    /// <summary>
    /// Generates a unique event ID based on timestamp
    /// </summary>
    private static long GenerateEventId()
    {
        var now = DateTime.UtcNow;
        var ticks = now.Ticks;
        var eventId = ticks & 0x7FFFFFFFFFFFFFFF; // Ensure positive
        return eventId;
    }
}