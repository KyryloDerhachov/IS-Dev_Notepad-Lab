using AuthApp.Application.DTOs;
using AuthApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AuthApp.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        _logger.LogInformation("User login request received: {Username} {pass}", request.Username, request.Password );
        var result = await _authService.LoginAsync(request.Username, request.Password);

        if (!result.Success)
        {
            _logger.LogWarning("Failed user login: {Username}", request.Username);
            return Unauthorized(result);
        }

        return Ok(new
        {
            success = true,
            token = result.token,
        });
    }
}