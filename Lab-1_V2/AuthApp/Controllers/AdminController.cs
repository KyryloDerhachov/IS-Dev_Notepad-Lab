using AuthApp.Application.DTOs;
using AuthApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApp.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Policy = "AdminOnly")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _adminService.GetAllUsersAsync();
        var result = users.Select(u => new
        {
            u.Id,
            u.Username,
            u.NickName,
            u.FirstName,
            u.LastName,
            u.DateOfBirth,
            u.Status,
            u.Role,
            u.IsActive,
            HasAccess = u.HasAccess()
        });
        return Ok(result);
    }

    [HttpPut("users/{id:guid}/role")]
    public async Task<IActionResult> SetRole(Guid id, [FromBody] string role)
    {
        await _adminService.SetUserRoleAsync(id, role);
        return Ok(new { message = "Role updated successfully" });
    }

    [HttpPut("users/{id:guid}/access")]
    public async Task<IActionResult> SetAccess(Guid id, [FromBody] bool grant)
    {
        if (grant)
            await _adminService.ActivateUserAsync(id);
        else
            await _adminService.DeactivateUserAsync(id);

        return Ok(new { message = "Access updated" });
    }
    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] AdminCreateOrUpdateUserRequest request)
    {
        try
        {
            var user = await _adminService.CreateUserAsync(request);
            return CreatedAtAction(nameof(GetAllUsers), new { success = true, data = user });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpPut("users/{id}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] AdminCreateOrUpdateUserRequest request)
    {
        try
        {
            await _adminService.UpdateUserAsync(id, request);
            return Ok(new { success = true, message = "User updated" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        try
        {
            await _adminService.DeleteUserAsync(id);
            return Ok(new { success = true, message = "User deleted" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

}