using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Techassignment.Services;

namespace Techassignment.Controllers;

/// <summary>
/// Represents tree node API
/// </summary>
[ApiController]
[Route("api.user.tree.node")]
[Authorize]
public class TreeNodeController : ControllerBase
{
    private readonly TreeService _treeService;
    
    public TreeNodeController(TreeService treeService)
    {
        _treeService = treeService;
    }
    
    /// <summary>
    /// Create a new node in your tree. You must specify a parent node ID
    /// that belongs to your tree or don't pass parent ID to create tree first level node.
    /// A new node name must be unique across all siblings.
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromQuery] string treeName, [FromQuery] long? parentNodeId, [FromQuery] string nodeName)
    {
        await _treeService.CreateNodeAsync(treeName, parentNodeId, nodeName);
        return Ok();
    }
    
    /// <summary>
    /// Delete an existing node and all its descendants
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromQuery] long nodeId)
    {
        await _treeService.DeleteNodeAsync(nodeId);
        return Ok();
    }
    
    /// <summary>
    /// Rename an existing node in your tree. A new name of the node must be unique across all siblings.
    /// </summary>
    [HttpPost("rename")]
    public async Task<IActionResult> Rename([FromQuery] long nodeId, [FromQuery] string newNodeName)
    {
        await _treeService.RenameNodeAsync(nodeId, newNodeName);
        return Ok();
    }
}