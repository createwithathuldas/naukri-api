using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Extensions;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Route("api/contests")]
public class ContestsController : ControllerBase
{
    private readonly ContestService _contests;

    public ContestsController(ContestService contests) => _contests = contests;

    [HttpGet]
    public async Task<ActionResult<ContestsListResponse>> List([FromQuery] string? status = "all") =>
        Ok(await _contests.GetContestsAsync(status));

    [HttpGet("enrolled")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<EnrolledContestsResponse>> Enrolled() =>
        Ok(await _contests.GetEnrolledAsync(User.GetUserId()));

    [HttpGet("completed")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<CompletedContestsResponse>> Completed() =>
        Ok(await _contests.GetCompletedAsync(User.GetUserId()));

    [HttpGet("{id}")]
    public async Task<ActionResult<ContestDetailDto>> GetById(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var contestId)) return BadRequest();
        return Ok(await _contests.GetByIdAsync(contestId));
    }

    [HttpPost("{id}/enroll")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<EnrollContestResponse>> Enroll(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var contestId)) return BadRequest();
        return Ok(await _contests.EnrollAsync(User.GetUserId(), contestId));
    }

    [HttpGet("{id}/result")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<ContestResultDto>> Result(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var contestId)) return BadRequest();
        return Ok(await _contests.GetResultAsync(User.GetUserId(), contestId));
    }
}
