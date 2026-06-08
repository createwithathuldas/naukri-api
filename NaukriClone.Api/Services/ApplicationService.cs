using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Data;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Enums;
using NaukriClone.Api.Helpers;

namespace NaukriClone.Api.Services;

public class ApplicationService
{
    private readonly ApplicationDbContext _db;

    public ApplicationService(ApplicationDbContext db) => _db = db;

    public async Task<ApplicationsListResponse> GetApplicationsAsync(Guid userId, int page, int limit)
    {
        var query = _db.JobApplications.Include(a => a.Job).ThenInclude(j => j.Company)
            .Include(a => a.Job).ThenInclude(j => j.Recruiter)
            .Where(a => a.UserId == userId && a.Status != ApplicationStatus.Withdrawn);

        var total = await query.CountAsync();
        var apps = await query.OrderByDescending(a => a.AppliedAt)
            .Skip((page - 1) * limit).Take(limit).ToListAsync();

        return new ApplicationsListResponse(total, apps.Select(a => new ApplicationListItemDto(
            IdHelper.ToExternalId(a.Id, "app"), IdHelper.ToExternalId(a.JobId, "j"),
            a.Job.Title, a.Job.Company?.Name ?? a.Job.Recruiter.CompanyName,
            a.Status.ToString().ToLowerInvariant(), a.AppliedAt)).ToList());
    }

    public async Task<ApplicationDetailDto> GetApplicationAsync(Guid userId, Guid appId)
    {
        var app = await _db.JobApplications.Include(a => a.Job).ThenInclude(j => j.Company)
            .Include(a => a.Job).ThenInclude(j => j.Recruiter)
            .FirstOrDefaultAsync(a => a.Id == appId && a.UserId == userId)
            ?? throw new KeyNotFoundException();

        var history = JsonHelper.Deserialize<List<StatusHistoryItemDto>>(app.StatusHistoryJson) ?? [];

        return new ApplicationDetailDto(
            IdHelper.ToExternalId(app.Id, "app"), IdHelper.ToExternalId(app.JobId, "j"),
            app.Job.Title, app.Job.Company?.Name ?? app.Job.Recruiter.CompanyName,
            app.Status.ToString().ToLowerInvariant(), app.AppliedAt,
            history, app.ResumeUrl, app.CoverNote);
    }

    public async Task<JobInvitesResponse> GetInvitesAsync(Guid userId)
    {
        var invites = await _db.JobInvites.Include(i => i.Job).ThenInclude(j => j.Company)
            .Include(i => i.Job).ThenInclude(j => j.Recruiter)
            .Where(i => i.UserId == userId).ToListAsync();

        return new JobInvitesResponse(invites.Count, invites.Select(i => new JobInviteDto(
            IdHelper.ToExternalId(i.JobId, "j"), i.Job.Title,
            i.Job.Company?.Name ?? i.Job.Recruiter.CompanyName,
            i.InviteMessage, i.WalkInLocation,
            i.WalkInDate?.ToString("yyyy-MM-dd"), i.SentAt)).ToList());
    }

    public async Task<ApplicationStatusSummaryDto> GetStatusSummaryAsync(Guid userId)
    {
        var apps = await _db.JobApplications.Where(a => a.UserId == userId).ToListAsync();
        return new ApplicationStatusSummaryDto(
            apps.Count(a => a.Status == ApplicationStatus.Applied),
            apps.Count(a => a.Status == ApplicationStatus.Shortlisted),
            apps.Count(a => a.Status == ApplicationStatus.Interview),
            apps.Count(a => a.Status == ApplicationStatus.Offered),
            apps.Count(a => a.Status == ApplicationStatus.Rejected));
    }

    public async Task<MessageResponse> WithdrawAsync(Guid userId, Guid appId)
    {
        var app = await _db.JobApplications.FirstOrDefaultAsync(a => a.Id == appId && a.UserId == userId)
            ?? throw new KeyNotFoundException();
        app.Status = ApplicationStatus.Withdrawn;
        await _db.SaveChangesAsync();
        return new MessageResponse("Application withdrawn");
    }
}
