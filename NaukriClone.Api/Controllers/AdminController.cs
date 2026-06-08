using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Authorize(Roles = "admin,subadmin")]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly AdminService _admin;

    public AdminController(AdminService admin) => _admin = admin;

    [HttpGet("users")]
    public async Task<ActionResult<AdminUsersListResponse>> Users(
        [FromQuery] string? role = "all", [FromQuery] string? status = "active",
        [FromQuery] int page = 1, [FromQuery] int limit = 50) =>
        Ok(await _admin.GetUsersAsync(role, status, page, limit));

    [HttpPut("users/{id}/status")]
    public async Task<ActionResult<UpdateUserStatusResponse>> UpdateUserStatus(
        string id, UpdateUserStatusRequest req)
    {
        if (!IdHelper.TryParseExternalId(id, out var userId)) return BadRequest();
        return Ok(await _admin.UpdateUserStatusAsync(userId, req));
    }

    [HttpGet("jobs")]
    public async Task<ActionResult<AdminJobsListResponse>> Jobs(
        [FromQuery] string? status = "all", [FromQuery] int page = 1, [FromQuery] int limit = 50) =>
        Ok(await _admin.GetJobsAsync(status, page, limit));

    [HttpPut("jobs/{id}/status")]
    public async Task<ActionResult<UpdateJobStatusResponse>> UpdateJobStatus(
        string id, UpdateJobStatusRequest req)
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _admin.UpdateJobStatusAsync(jobId, req));
    }

    [HttpGet("analytics")]
    public async Task<ActionResult<AdminAnalyticsDto>> Analytics([FromQuery] string? period = "30d") =>
        Ok(await _admin.GetAnalyticsAsync(period));
}
