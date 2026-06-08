using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Data;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Models;
using NaukriClone.Api.Services.Interfaces;

namespace NaukriClone.Api.Services;

public class ResumeService
{
    private readonly ApplicationDbContext _db;
    private readonly IFileStorageService _files;

    public ResumeService(ApplicationDbContext db, IFileStorageService files)
    {
        _db = db;
        _files = files;
    }

    public async Task<ResumeTemplatesResponse> GetTemplatesAsync()
    {
        var templates = await _db.ResumeTemplates.ToListAsync();
        return new ResumeTemplatesResponse(
            templates.Select(t => new ResumeTemplateDto(
                IdHelper.ToExternalId(t.Id, "tmpl"), t.Name, t.Style, t.PreviewUrl)).ToList(),
            templates.Sum(t => t.DownloadCount));
    }

    public async Task<GenerateResumeResponse> GenerateAsync(Guid userId, GenerateResumeRequest req)
    {
        if (!IdHelper.TryParseExternalId(req.TemplateId, out var templateId))
            throw new ArgumentException("Invalid template ID");

        var template = await _db.ResumeTemplates.FindAsync(templateId) ?? throw new KeyNotFoundException();
        template.DownloadCount++;

        var resume = new GeneratedResume
        {
            UserId = userId,
            TemplateId = templateId,
            ResumeUrl = $"/uploads/generated/res_{Guid.NewGuid():N}.pdf",
            ProfileDataJson = JsonHelper.Serialize(req.ProfileData)
        };
        _db.GeneratedResumes.Add(resume);
        await _db.SaveChangesAsync();

        return new GenerateResumeResponse(
            IdHelper.ToExternalId(resume.Id, "res"), resume.ResumeUrl, "Resume generated successfully");
    }

    public async Task<(byte[] Content, string FileName, string ContentType)?> DownloadAsync(Guid userId, Guid resumeId)
    {
        var resume = await _db.GeneratedResumes.FirstOrDefaultAsync(r => r.Id == resumeId && r.UserId == userId)
            ?? throw new KeyNotFoundException();
        return await _files.GetFileAsync(resume.ResumeUrl)
            ?? (new byte[] { 0x25, 0x50, 0x44, 0x46 }, "resume.pdf", "application/pdf");
    }
}
