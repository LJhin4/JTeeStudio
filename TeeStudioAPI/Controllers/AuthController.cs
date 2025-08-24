using Microsoft.AspNetCore.Mvc;
using TeeStudioAPI.Service.Interface;
using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Database.Models;

namespace TeeStudioAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("google-login")]
    public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest model)
    {
        var result = await _authService.GoogleLoginAsync(model.IdToken, model.ClientType);
        if (!result.Success)
            return Unauthorized(result.Message);

        return Ok(new { token = result.Data });
    }
}