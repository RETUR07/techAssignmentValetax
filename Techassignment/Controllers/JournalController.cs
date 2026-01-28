using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Techassignment.Models;
using Techassignment.Services;

namespace Techassignment.Controllers;

/// <summary>
/// Represents journal API
/// </summary>
[ApiController]
[Route("api.user.journal")]
public class JournalController : ControllerBase
{
    private readonly JournalService _journalService;
    
    public JournalController(JournalService journalService)
    {
        _journalService = journalService;
    }
    
    /// <summary>
    /// Provides the pagination API. Skip means the number of items should be skipped by server. Take means the maximum number items should be returned by server. All fields of the filter are optional.
    /// </summary>
    [HttpPost("getRange")]
    [Authorize]
    public async Task<ActionResult<MRange_MJournalInfo>> GetRange([FromQuery] int skip, [FromQuery] int take, [FromBody] VJournalFilter? filter)
    {
        var result = await _journalService.GetRangeAsync(skip, take, filter);
        return Ok(result);
    }
    
    /// <summary>
    /// Returns the information about a particular event by ID.
    /// </summary>
    [HttpPost("getSingle")]
    [Authorize]
    public async Task<ActionResult<ExceptionJournalDetail>> GetSingle([FromQuery] long id)
    {
        var journal = await _journalService.GetSingleDetailAsync(id);
        
        if (journal == null)
        {
            return NotFound();
        }
        
        return Ok(journal);
    }
}