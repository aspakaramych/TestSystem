using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestSystem.Core.Constants;
using TestSystem.Core.DTOs.AuthService;
using TestSystem.Core.Entity;
using TestSystem.Core.Interfaces;

namespace AuthService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }
    
    [HttpGet("health")]
    public Task<IActionResult> HealthCheck()
    {
        _logger.LogInformation("Health check endpoint called.");
        return Task.FromResult<IActionResult>(Ok(new { status = HealthStatus.Healthy }));
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        _logger.LogInformation($"Login request called. Email: {request.Email} Password: {request.Password}");  
        if (!ModelState.IsValid)
        {
            return ValidationFailed();
        }

        try
        {
            var response = await _authService.LoginAsync(request);
            return Ok(response);
        }
        catch (Exception exception)
        {
            return HandleLoginException(exception);
        }
    }
    
    private IActionResult HandleLoginException(Exception exception)
    {
        switch (exception)
        {
            case KeyNotFoundException:
                _logger.LogWarning(exception.Message);
                return NotFound(exception.Message);
            case UnauthorizedAccessException:
                _logger.LogWarning(exception.Message);
                return Unauthorized(exception.Message);
            default:
                _logger.LogError(exception.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, exception.Message);
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        _logger.LogInformation($"Register request called. Email: {request.Email} Password: {request.Password}");  
        if (!ModelState.IsValid)
        {
            return ValidationFailed();
        }

        try
        {
            await _authService.RegisterAsync(request);
            return StatusCode(StatusCodes.Status201Created);
        }
        catch (Exception exception)
        {
            return HandleRegisterException(exception);
        }
    }

    private IActionResult HandleRegisterException(Exception exception)
    {
        switch (exception)
        {
            case ArgumentException:
                _logger.LogWarning(exception.Message);
                return Conflict(exception.Message);
            default:
                _logger.LogError(exception.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, exception.Message);
        }
    }

    private IActionResult ValidationFailed()
    {
        return BadRequest(new
        {
            success = false,
            message = "Validation failed",
            errors = ModelState.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
            )
        });
    }

    // Оба метода вызываются nginx (auth_request). При успехе nginx передаёт значение
    // заголовка X-User-Id из ответа в остальные сервисы.
    [HttpGet("validate")]
    [Authorize]
    public async Task<IActionResult> Validate()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ??
                          User.FindFirst(JwtRegisteredClaimNames.Sub);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized();
        }
        Response.Headers.Add(HeaderNames.UserId, userId.ToString());
        return Ok();
    }

    // То же самое, но пропускает только пользователей с ролью Admin.
    [HttpGet("validate_admin")]
    [Authorize]
    public async Task<IActionResult> ValidateRole()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ??
                          User.FindFirst(JwtRegisteredClaimNames.Sub);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized();
        }
        var roleClaim = User.FindFirst(ClaimTypes.Role);
        if (roleClaim == null || roleClaim.Value != nameof(UserRole.Admin))
        {
            return Forbid();
        }
        else
        {
            Response.Headers.Add(HeaderNames.UserId, userId.ToString());
            return Ok();
        }
    }
}