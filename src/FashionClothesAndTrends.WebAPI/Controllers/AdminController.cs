using FashionClothesAndTrends.Application.Services.Interfaces;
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
