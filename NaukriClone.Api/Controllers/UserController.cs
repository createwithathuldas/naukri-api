using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Extensions;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Authorize(Roles = "user,admin")]
[Route("api/user")]
public class UserController : ControllerBase
{
    private readonly UserProfileService _profile;

    public UserController(UserProfileService profile) => _profile = profile;

    [HttpGet("profile")]
    public async Task<ActionResult<UserProfileDto>> GetProfile() =>
        Ok(await _profile.GetProfileAsync(User.GetUserId()));

    [HttpPut("profile")]
    public async Task<ActionResult<UpdateProfileResponse>> UpdateProfile(UpdateProfileRequest req) =>
        Ok(await _profile.UpdateProfileAsync(User.GetUserId(), req));

    [HttpPost("profile/photo")]
    public async Task<ActionResult<PhotoUploadResponse>> UploadPhoto(IFormFile photo) =>
        Ok(await _profile.UploadPhotoAsync(User.GetUserId(), photo));

    [HttpPost("profile/resume")]
    public async Task<ActionResult<ResumeUploadResponse>> UploadResume(IFormFile resume) =>
        Ok(await _profile.UploadResumeAsync(User.GetUserId(), resume));

    [HttpGet("profile/performance")]
    public async Task<ActionResult<ProfilePerformanceDto>> GetPerformance() =>
        Ok(await _profile.GetPerformanceAsync(User.GetUserId()));

    [HttpGet("notifications")]
    public async Task<ActionResult<NotificationsListDto>> GetNotifications([FromQuery] int page = 1, [FromQuery] int limit = 20) =>
        Ok(await _profile.GetNotificationsAsync(User.GetUserId(), page, limit));

    [HttpPut("notifications/{id}/read")]
    public async Task<ActionResult<MessageResponse>> MarkRead(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var notificationId))
            return BadRequest("Invalid notification ID");
        return Ok(await _profile.MarkNotificationReadAsync(User.GetUserId(), notificationId));
    }
}
