using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Techassignment.Models;
using Techassignment.Services;

namespace Techassignment.Controllers;

/// <summary>
/// Represents auth API
/// </summary>

[AllowAnonymous]
[ApiController]
[Route("api.user.partner")]
public class PartnerController : ControllerBase
{
    private readonly AuthService _authService;
    
    public PartnerController(AuthService authService)
    {
        _authService = authService;
    }
    
    /// <summary>
    /// (Optional) Saves user by unique code and returns auth token required on all other requests, if implemented.
    /// </summary>
    [HttpPost("rememberMe")]
    public ActionResult<TokenInfo> RememberMe([FromQuery] string code)
    {
        var token = _authService.RememberMe(code);
        return Ok(token);
    }
}