using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Extensions;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Authorize(Roles = "recruiter")]
[Route("api/recruiter/jobs")]
public class RecruiterJobsController : ControllerBase
{
    private readonly RecruiterService _recruiter;

    public RecruiterJobsController(RecruiterService recruiter) => _recruiter = recruiter;

    [HttpGet]
    public async Task<ActionResult<RecruiterJobsListResponse>> List(
        [FromQuery] string? status = "all", [FromQuery] int page = 1, [FromQuery] int limit = 20) =>
        Ok(await _recruiter.GetJobsAsync(User.GetUserId(), status, page, limit));

    [HttpPost]
    public async Task<ActionResult<PostJobResponse>> Post(PostJobRequest req) =>
        Ok(await _recruiter.PostJobAsync(User.GetUserId(), req));

    [HttpGet("{id}")]
    public async Task<ActionResult<RecruiterJobDetailDto>> GetById(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _recruiter.GetJobAsync(User.GetUserId(), jobId));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<MessageResponse>> Update(string id, PostJobRequest req)
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _recruiter.UpdateJobAsync(User.GetUserId(), jobId, req));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<MessageResponse>> Delete(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _recruiter.DeleteJobAsync(User.GetUserId(), jobId));
    }

    [HttpPost("{id}/close")]
    public async Task<ActionResult<CloseJobResponse>> Close(string id, CloseJobRequest req)
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _recruiter.CloseJobAsync(User.GetUserId(), jobId, req));
    }

    [HttpPost("{id}/repost")]
    public async Task<ActionResult<RepostJobResponse>> Repost(string id, RepostJobRequest req)
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _recruiter.RepostJobAsync(User.GetUserId(), jobId, req));
    }

    [HttpGet("{id}/applicants")]
    public async Task<ActionResult<ApplicantsListResponse>> Applicants(string id,
        [FromQuery] string? status = "all", [FromQuery] int page = 1,
        [FromQuery] int limit = 20, [FromQuery] string? sortBy = "appliedAt")
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _recruiter.GetApplicantsAsync(User.GetUserId(), jobId, status, page, limit, sortBy));
    }
}
