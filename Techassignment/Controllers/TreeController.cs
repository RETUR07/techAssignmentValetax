using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Techassignment.Models;
using Techassignment.Services;

namespace Techassignment.Controllers;

/// <summary>
/// Represents entire tree API
/// </summary>
[ApiController]
[Route("api.user.tree")]
[Authorize]
public class TreeController : ControllerBase
{
    private readonly TreeService _treeService;
    
    public TreeController(TreeService treeService)
    {
        _treeService = treeService;
    }
    
    /// <summary>
    /// Returns your entire tree. If your tree doesn't exist it will be created automatically.
    /// </summary>
    [HttpPost("get")]
    public async Task<ActionResult<MNode>> Get([FromQuery] string treeName)
    {
        var tree = await _treeService.GetOrCreateTreeAsync(treeName);
        return Ok(tree);
    }
}