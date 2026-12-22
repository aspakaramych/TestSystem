using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TestSystem.Core.Configuration;
using TestSystem.Core.DTOs.PackageService;
using TestSystem.Core.Interfaces;
using TestSystem.Infrastructure.Extensions;

namespace PackageService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PackageController : ControllerBase
{
    private readonly IPackageService _packageService;
    private readonly PaginationOptions _paginationOptions;

    public PackageController(IPackageService packageService, IOptions<PaginationOptions> paginationOptions)
    {
        _packageService = packageService;
        _paginationOptions = paginationOptions.Value;
    }
    
    [HttpPost("task/{taskId}/send/code")]
    public async Task<IActionResult> SendCode(Guid taskId, [FromBody] PackageRequest request)
    {
        var userId = Request.GetUserId();
        try
        {
            await _packageService.CreatePackage(taskId, userId, request);
            return Ok();
        }
        catch (Exception exception)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, exception.Message);
        }
    }
    [HttpGet("packages")]
    public async Task<IActionResult> GetPackages([FromQuery] int? page = null, [FromQuery] int? pageSize = null)
    {
        var userId = Request.GetUserId();
        var packages = await _packageService.GetPaginatedPackages(
            page ?? _paginationOptions.DefaultPage,
            pageSize ?? _paginationOptions.DefaultPageSize,
            userId);
        return Ok(packages);
    }
}