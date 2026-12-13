using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class UsersController : BaseApiController
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // Looking up other users returns their email and profile, so it is an admin tool.
    [Authorize(Policy = "RequireAdminRole")]
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUserById(string id)
    {
        return Ok(await _userService.GetUserByIdAsync(id));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpGet("username/{username}")]
    public async Task<ActionResult<UserDto>> GetUserByUsername(string username)
    {
        return Ok(await _userService.GetUserByUsernameAsync(username));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpGet("email/{email}")]
    public async Task<ActionResult<UserDto>> GetUserByEmail(string email)
    {
        return Ok(await _userService.GetUserByEmailAsync(email));
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAllUsers()
    {
        return Ok(await _userService.GetAllUsersAsync());
    }

    [Authorize(Policy = "RequireAdminRole")]
    [HttpGet("search/{name}")]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> SearchUsersByName(string name)
    {
        return Ok(await _userService.SearchUsersByNameAsync(name));
    }

    [HttpGet("address")]
    public async Task<ActionResult<AddressDto>> GetUserAddress()
    {
        return Ok(await _userService.GetUserAddress(User.GetRequiredUserName()));
    }

    [HttpPut("address")]
    public async Task<ActionResult<AddressDto>> UpdateUserAddress(AddressDto address)
    {
        return Ok(await _userService.UpdateUserAddress(address, User.GetRequiredUserName()));
    }
}
