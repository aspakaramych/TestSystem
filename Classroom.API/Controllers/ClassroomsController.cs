using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestSystem.Core.Constants;
using TestSystem.Core.DTOs.ClassRoomService;
using TestSystem.Core.Interfaces;

namespace Classroom.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassroomsController : ControllerBase
{
    private readonly IClassRoomService _classRoomService;
    private readonly ILogger<ClassroomsController> _logger;

    public ClassroomsController(IClassRoomService classRoomService, ILogger<ClassroomsController> logger)
    {
        _classRoomService = classRoomService;
        _logger = logger;
    }
    
    [HttpGet("classrooms")]
    public async Task<IActionResult> GetClassRooms()
    {
        var userIdHeader = Request.Headers[HeaderNames.UserId].ToString();
        Guid.TryParse(userIdHeader, out var userId);

        try
        {
            var classRooms = await _classRoomService.GetClassRoomsAsync(userId);
            return Ok(classRooms);
        }
        catch (Exception exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, exception.Message);
        }
    }

    [HttpPost("classrooms")]
    public async Task<IActionResult> CreateClassRoom([FromBody] ClassRoomCreateRequest request)
    {
        var userIdHeader = Request.Headers[HeaderNames.UserId].ToString();
        Guid.TryParse(userIdHeader, out var userId);
        try
        {
            await _classRoomService.CreateClassRoomAsync(request, userId);
            return StatusCode(StatusCodes.Status201Created);
        }
        catch (Exception exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, exception.Message);
        }
    }
    [HttpGet("health")]
    public Task<IActionResult> HealthCheck()
    {
        _logger.LogInformation("Health check endpoint called.");
        return Task.FromResult<IActionResult>(Ok(new { status = HealthStatus.Healthy }));
    }
}