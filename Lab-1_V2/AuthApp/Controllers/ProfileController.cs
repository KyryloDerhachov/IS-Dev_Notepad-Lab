using System.Security.Claims;
using System.Text.RegularExpressions;
using AuthApp.Application.DTOs;
using AuthApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthApp.Controllers;

[Route("api/")]
[ApiController]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;
    private readonly ILogger<AuthController> _logger;

    public ProfileController(IProfileService profileService, ILogger<AuthController> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<IActionResult> GetProfile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                           ?? User.FindFirst("sub");

        if (userIdClaim == null)
        {
            return Unauthorized(new { message = "User ID not found in token" });
        }
        Guid.TryParse(userIdClaim.Value, out Guid userId);
        var profileFromDb = await _profileService.GetProfileAsync(userId);
        var response = new ProfileResponse(
            Id: userId,
            Username: profileFromDb?.Username,
            NickName: profileFromDb?.NickName,
            FirstName: profileFromDb?.FirstName,
            LastName: profileFromDb?.LastName,
            DateOfBirth: profileFromDb?.DateOfBirth,
            Sex: (int?)profileFromDb?.Sex,
            Status: (int?)profileFromDb?.Status,
            PhotoUrl: profileFromDb?.Photo == null
                ? null
                : profileFromDb.Photo
        );
        return Ok(new { success = true, data = response });
    }

    [HttpPut("profile")]
    [Authorize]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var allowedPattern = "^[a-zA-Zа-яА-ЯёЁ0-9]+$";

        if (string.IsNullOrWhiteSpace(request.NickName))
        {
            return BadRequest(new
            {
                success = false,
                message = "Nickname is a required"
            });
        }
        if (!Regex.IsMatch(request.NickName, allowedPattern))
        {
            return BadRequest(new
            {
                success = false,
                message = "Nickname contains invalid characters"
            });
        }

        if (!string.IsNullOrWhiteSpace(request.FirstName) && !Regex.IsMatch(request.FirstName, allowedPattern))
        {
            return BadRequest(new
            {
                success = false,
                message = "The name contains invalid characters"
            });
        }
        if (!string.IsNullOrWhiteSpace(request.LastName) && !Regex.IsMatch(request.LastName, allowedPattern))
        {
            return BadRequest(new
            {
                success = false,
                message = "The last name contains invalid characters"
            });
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                       ?? User.FindFirst("sub");

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        { return Unauthorized(new { success = false, message = "Invalid user token" }); }

        var result = await _profileService.UpdateProfileAsync(userId, request);

        if (!result.Success)
        { return BadRequest(new { success = false, message = result.ErrorMessage ?? "Profile update error" }); }

        return Ok(new { success = true, message = "Profile successfully updated" });
    }

    [HttpPost("profile/photo")]
    [Authorize]
    public async Task<IActionResult> UploadPhoto(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File is empty");
        if (file.Length > 1 * 1024 * 1024)
        {
            return BadRequest(new { success = false, message = "The photo size must not exceed 1 MB." });
        }
        var allowedTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg", "image/jpg", "image/png", "image/webp"
        };

        if (!allowedTypes.Contains(file.ContentType))
        {
            return BadRequest(new
            {
                success = false,
                message = "Unsupported format"
            });
        }
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
        Directory.CreateDirectory(uploadsPath);

        var fileName = $"{userId}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadsPath, fileName);
        if (System.IO.File.Exists(filePath))
        {
            try
            {
                System.IO.File.Delete(filePath);
            }
            catch
            {
            }
        }
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var photoUrl = $"/uploads/{fileName}";

        await _profileService.UpdatePhotoAsync(userId, photoUrl);

        return Ok(new { success = true, message = "Photo successfully uploaded", photoUrl });
    }

}