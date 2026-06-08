using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Extensions;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Authorize(Roles = "user")]
[Route("api/applications")]
public class ApplicationsController : ControllerBase
{
    private readonly ApplicationService _apps;

    public ApplicationsController(ApplicationService apps) => _apps = apps;

    [HttpGet]
    public async Task<ActionResult<ApplicationsListResponse>> List([FromQuery] int page = 1, [FromQuery] int limit = 20) =>
        Ok(await _apps.GetApplicationsAsync(User.GetUserId(), page, limit));

    [HttpGet("invites")]
    public async Task<ActionResult<JobInvitesResponse>> Invites() =>
        Ok(await _apps.GetInvitesAsync(User.GetUserId()));

    [HttpGet("status-summary")]
    public async Task<ActionResult<ApplicationStatusSummaryDto>> StatusSummary() =>
        Ok(await _apps.GetStatusSummaryAsync(User.GetUserId()));

    [HttpGet("{id}")]
    public async Task<ActionResult<ApplicationDetailDto>> GetById(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var appId)) return BadRequest();
        return Ok(await _apps.GetApplicationAsync(User.GetUserId(), appId));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<MessageResponse>> Withdraw(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var appId)) return BadRequest();
        return Ok(await _apps.WithdrawAsync(User.GetUserId(), appId));
    }
}
