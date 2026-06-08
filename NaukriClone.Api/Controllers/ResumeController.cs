using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Extensions;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services;

namespace NaukriClone.Api.Controllers;

[ApiController]
[Authorize(Roles = "user")]
[Route("api/resume")]
public class ResumeController : ControllerBase
{
    private readonly ResumeService _resume;

    public ResumeController(ResumeService resume) => _resume = resume;

    [HttpGet("templates")]
    public async Task<ActionResult<ResumeTemplatesResponse>> Templates() =>
        Ok(await _resume.GetTemplatesAsync());

    [HttpPost("generate")]
    public async Task<ActionResult<GenerateResumeResponse>> Generate(GenerateResumeRequest req) =>
        Ok(await _resume.GenerateAsync(User.GetUserId(), req));

    [HttpGet("download/{id}")]
    public async Task<IActionResult> Download(string id)
    {
        if (!IdHelper.TryParseExternalId(id, out var resumeId)) return BadRequest();
        var file = await _resume.DownloadAsync(User.GetUserId(), resumeId);
        if (file == null) return NotFound();
        return File(file.Value.Content, file.Value.ContentType, file.Value.FileName);
    }
}
