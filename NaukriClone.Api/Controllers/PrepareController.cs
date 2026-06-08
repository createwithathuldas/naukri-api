using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Extensions;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Route("api/prepare")]
public class PrepareController : ControllerBase
{
    private readonly PrepareService _prepare;

    public PrepareController(PrepareService prepare) => _prepare = prepare;

    [HttpGet("rolesense")]
    public async Task<ActionResult<RolesenseResponse>> Rolesense(
        [FromQuery] string? degree, [FromQuery] string? popularity) =>
        Ok(await _prepare.GetRolesenseAsync(degree, popularity));

    [HttpPost("rolesense/readiness-test")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<ReadinessTestResponse>> ReadinessTest(ReadinessTestRequest req) =>
        Ok(await _prepare.StartReadinessTestAsync(User.GetUserId(), req.RoleId));

    [HttpPost("ncat/start")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<NcatStartResponse>> NcatStart(NcatStartRequest req) =>
        Ok(await _prepare.StartNcatAsync(User.GetUserId(), req.AttemptType));

    [HttpPost("ncat/submit")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<NcatSubmitResponse>> NcatSubmit(NcatSubmitRequest req) =>
        Ok(await _prepare.SubmitNcatAsync(User.GetUserId(), req));

    [HttpGet("expert-speak")]
    public async Task<ActionResult<ExpertSpeakResponse>> ExpertSpeak([FromQuery] int page = 1, [FromQuery] int limit = 10) =>
        Ok(await _prepare.GetExpertSpeakAsync(page, limit));

    [HttpGet("interview-qa")]
    public async Task<ActionResult<InterviewQaListResponse>> InterviewQa([FromQuery] int page = 1, [FromQuery] int limit = 10) =>
        Ok(await _prepare.GetInterviewQaAsync(page, limit));

    [HttpGet("interview-qa/{id}")]
    [Authorize(Roles = "user")]
    public async Task<ActionResult<InterviewQaDetailDto>> InterviewQaDetail(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var questionId)) return BadRequest();
        return Ok(await _prepare.GetInterviewQaDetailAsync(User.GetUserId(), questionId));
    }

    [HttpGet("career-guidance")]
    public async Task<ActionResult<CareerGuidanceResponse>> CareerGuidance(
        [FromQuery] string? category, [FromQuery] int page = 1, [FromQuery] int limit = 10) =>
        Ok(await _prepare.GetCareerGuidanceAsync(category, page, limit));
}
