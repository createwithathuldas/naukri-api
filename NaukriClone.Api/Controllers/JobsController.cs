using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Extensions;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    private readonly JobService _jobs;

    public JobsController(JobService jobs) => _jobs = jobs;

    [HttpGet("search")]
    public async Task<ActionResult<JobSearchResponse>> Search(
        [FromQuery] string? keyword, [FromQuery] string? exp, [FromQuery] string? location,
        [FromQuery] string? jobType, [FromQuery] int page = 1, [FromQuery] int limit = 20) =>
        Ok(await _jobs.SearchAsync(keyword, exp, location, jobType, page, limit));

    [HttpGet("recommended")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<RecommendedJobsResponse>> Recommended(
        [FromQuery] string tab = "applies", [FromQuery] int page = 1, [FromQuery] int limit = 10) =>
        Ok(await _jobs.GetRecommendedAsync(User.GetUserId(), tab, page, limit));

    [HttpGet("categories")]
    public async Task<ActionResult<CategoriesResponse>> Categories() =>
        Ok(await _jobs.GetCategoriesAsync());

    [HttpGet("saved")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<SavedJobsResponse>> Saved() =>
        Ok(await _jobs.GetSavedJobsAsync(User.GetUserId()));

    [HttpGet("alerts")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<JobAlertsResponse>> Alerts() =>
        Ok(await _jobs.GetAlertsAsync(User.GetUserId()));

    [HttpPost("alerts")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<CreateAlertResponse>> CreateAlert(CreateAlertRequest req) =>
        Ok(await _jobs.CreateAlertAsync(User.GetUserId(), req));

    [HttpDelete("alerts/{id}")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<MessageResponse>> DeleteAlert(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var alertId)) return BadRequest();
        return Ok(await _jobs.DeleteAlertAsync(User.GetUserId(), alertId));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<JobDetailDto>> GetById(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _jobs.GetByIdAsync(jobId));
    }

    [HttpPost("{id}/apply")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<ApplyJobResponse>> Apply(string id, ApplyJobRequest req)
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _jobs.ApplyAsync(User.GetUserId(), jobId, req));
    }

    [HttpPost("{id}/save")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<MessageResponse>> Save(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _jobs.SaveJobAsync(User.GetUserId(), jobId));
    }

    [HttpDelete("{id}/save")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<MessageResponse>> Unsave(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var jobId)) return BadRequest();
        return Ok(await _jobs.UnsaveJobAsync(User.GetUserId(), jobId));
    }
}
