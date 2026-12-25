using System.Security.Claims;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize(Policy = "RequireAdminRole")]
public class AdminController : BaseApiController
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    /// <summary>
    /// Exchanges the administrator's access token for a short-lived cookie that opens the Hangfire dashboard
    /// </summary>
    [HttpPost("jobs-session")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> OpenJobsSession()
    {
        var claims = User.Claims.Where(claim =>
            claim.Type is ClaimTypes.NameIdentifier or ClaimTypes.Name or ClaimTypes.Role);
        var identity = new ClaimsIdentity(claims, HangfireDashboardAuth.Scheme);

        await HttpContext.SignInAsync(HangfireDashboardAuth.Scheme, new ClaimsPrincipal(identity));
        return NoContent();
    }

    /// <summary>
    /// Ends the dashboard session, for example when the administrator signs out
    /// </summary>
    [HttpDelete("jobs-session")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> CloseJobsSession()
    {
        await HttpContext.SignOutAsync(HangfireDashboardAuth.Scheme);
        return NoContent();
    }

    [HttpGet("users-with-roles")]
    public async Task<ActionResult> GetUsersWithRoles(CancellationToken cancellationToken)
    {
        return Ok(await _adminService.GetUsersWithRoles(cancellationToken));
    }

    [HttpGet("roles")]
    public async Task<ActionResult> GetRoles(CancellationToken cancellationToken)
    {
        return Ok(await _adminService.GetRoles(cancellationToken));
    }

    [HttpPost("add-role")]
    public async Task<ActionResult> AddRole(string roleName)
    {
        return Ok(await _adminService.AddRole(roleName));
    }

    [HttpPost("edit-roles/{username}")]
    public async Task<ActionResult> EditRoles(string username, [FromQuery] string roles)
    {
        return Ok(await _adminService.EditRoles(username, roles));
    }

    [HttpDelete("delete-role")]
    public async Task<ActionResult> DeleteRole(string roleName)
    {
        return Ok(await _adminService.DeleteRole(roleName));
    }
}
