using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Extensions;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Route("api/recruiter")]
public class RecruiterController : ControllerBase
{
    private readonly RecruiterService _recruiter;

    public RecruiterController(RecruiterService recruiter) => _recruiter = recruiter;

    [HttpPost("register")]
    public async Task<ActionResult<RecruiterRegisterResponse>> Register(RecruiterRegisterRequest req) =>
        Ok(await _recruiter.RegisterAsync(req));

    [HttpPost("login")]
    public async Task<ActionResult<RecruiterLoginResponse>> Login(RecruiterLoginRequest req) =>
        Ok(await _recruiter.LoginAsync(req));

    [Authorize(Roles = "recruiter")]
    [HttpGet("profile")]
    public async Task<ActionResult<RecruiterProfileDto>> GetProfile() =>
        Ok(await _recruiter.GetProfileAsync(User.GetUserId()));

    [Authorize(Roles = "recruiter")]
    [HttpPut("profile")]
    public async Task<ActionResult<MessageResponse>> UpdateProfile(UpdateRecruiterProfileRequest req) =>
        Ok(await _recruiter.UpdateProfileAsync(User.GetUserId(), req));

    [Authorize(Roles = "recruiter")]
    [HttpGet("dashboard")]
    public async Task<ActionResult<RecruiterDashboardDto>> Dashboard() =>
        Ok(await _recruiter.GetDashboardAsync(User.GetUserId()));

    [Authorize(Roles = "recruiter")]
    [HttpGet("notifications")]
    public async Task<ActionResult<RecruiterNotificationsResponse>> Notifications(
        [FromQuery] int page = 1, [FromQuery] int limit = 20) =>
        Ok(await _recruiter.GetNotificationsAsync(User.GetUserId(), page, limit));
}
