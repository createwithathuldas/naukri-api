using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Extensions;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Authorize(Roles = "recruiter")]
[Route("api/recruiter/applicants")]
public class RecruiterApplicantsController : ControllerBase
{
    private readonly RecruiterService _recruiter;

    public RecruiterApplicantsController(RecruiterService recruiter) => _recruiter = recruiter;

    [HttpGet("{applicationId}")]
    public async Task<ActionResult<ApplicationDetailDto>> GetById(string applicationId)
    {
        if (!IdHelper.TryParseExternalId(applicationId, out var appId)) return BadRequest();
        return Ok(await _recruiter.GetApplicantDetailAsync(User.GetUserId(), appId));
    }

    [HttpPut("{applicationId}/status")]
    public async Task<ActionResult<UpdateApplicantStatusResponse>> UpdateStatus(
        string applicationId, UpdateApplicantStatusRequest req)
    {
        if (!IdHelper.TryParseExternalId(applicationId, out var appId)) return BadRequest();
        return Ok(await _recruiter.UpdateApplicantStatusAsync(User.GetUserId(), appId, req));
    }

    [HttpPost("{applicationId}/contact")]
    public async Task<ActionResult<ContactApplicantResponse>> Contact(
        string applicationId, ContactApplicantRequest req)
    {
        if (!IdHelper.TryParseExternalId(applicationId, out var appId)) return BadRequest();
        return Ok(await _recruiter.ContactApplicantAsync(User.GetUserId(), appId, req));
    }

    [HttpGet("{applicationId}/resume")]
    public async Task<IActionResult> DownloadResume(string applicationId)
    {
        if (!IdHelper.TryParseExternalId(applicationId, out var appId)) return BadRequest();
        var file = await _recruiter.DownloadResumeAsync(User.GetUserId(), appId);
        if (file == null) return NotFound();
        return File(file.Value.Content, file.Value.ContentType, file.Value.FileName);
    }

    [HttpPost("invite")]
    public async Task<ActionResult<BulkInviteResponse>> BulkInvite(BulkInviteRequest req) =>
        Ok(await _recruiter.BulkInviteAsync(User.GetUserId(), req));
}
