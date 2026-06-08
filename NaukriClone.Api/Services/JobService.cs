using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Data;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Enums;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Models;

namespace NaukriClone.Api.Services;

public class JobService
{
    private readonly ApplicationDbContext _db;

    public JobService(ApplicationDbContext db) => _db = db;

    public async Task<JobSearchResponse> SearchAsync(string? keyword, string? exp, string? location,
        string? jobType, int page, int limit)
    {
        var query = _db.Jobs
            .Include(j => j.Company)
            .Include(j => j.Recruiter)
            .Where(j => j.Status == JobStatus.Active || j.Status == JobStatus.Approved);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(j => j.Title.Contains(keyword) || j.Description.Contains(keyword)
                || j.SkillsJson.Contains(keyword));

        if (!string.IsNullOrWhiteSpace(location))
            query = query.Where(j => j.Location.Contains(location));

        if (!string.IsNullOrWhiteSpace(jobType) && Enum.TryParse<JobType>(jobType, true, out var jt))
            query = query.Where(j => j.JobType == jt);

        var total = await query.CountAsync();
        var jobs = await query.OrderByDescending(j => j.PostedAt)
            .Skip((page - 1) * limit).Take(limit).ToListAsync();

        return new JobSearchResponse(total, page, limit, jobs.Select(MapListItem).ToList());
    }

    public async Task<JobDetailDto> GetByIdAsync(Guid id)
    {
        var job = await _db.Jobs.Include(j => j.Company).Include(j => j.Recruiter)
            .FirstOrDefaultAsync(j => j.Id == id) ?? throw new KeyNotFoundException();
        return MapDetail(job);
    }

    public async Task<RecommendedJobsResponse> GetRecommendedAsync(Guid userId, string tab, int page, int limit)
    {
        var query = _db.Jobs.Include(j => j.Company).Include(j => j.Recruiter)
            .Where(j => j.Status == JobStatus.Active || j.Status == JobStatus.Approved);

        if (tab == "applies")
        {
            var appliedJobIds = await _db.JobApplications.Where(a => a.UserId == userId)
                .Select(a => a.JobId).ToListAsync();
            query = query.Where(j => appliedJobIds.Contains(j.Id) || j.Category == "Software & IT");
        }
        else if (tab == "software_dev")
            query = query.Where(j => j.Category == "Software & IT" || j.Title.Contains("Software") || j.Title.Contains("Developer"));
        else if (tab == "data_analytics")
            query = query.Where(j => j.Title.Contains("Data") || j.Title.Contains("Analyst"));

        var total = await query.CountAsync();
        var jobs = await query.OrderByDescending(j => j.PostedAt).Skip((page - 1) * limit).Take(limit).ToListAsync();
        return new RecommendedJobsResponse(tab, total, jobs.Select(MapListItem).ToList());
    }

    public async Task<ApplyJobResponse> ApplyAsync(Guid userId, Guid jobId, ApplyJobRequest req)
    {
        if (await _db.JobApplications.AnyAsync(a => a.UserId == userId && a.JobId == jobId))
            throw new InvalidOperationException("Already applied to this job");

        var user = await _db.Users.FindAsync(userId);
        var app = new JobApplication
        {
            UserId = userId,
            JobId = jobId,
            ResumeUrl = req.ResumeUrl ?? user?.ResumeUrl,
            CoverNote = req.CoverNote,
            StatusHistoryJson = JsonHelper.Serialize(new[] { new { status = "applied", timestamp = DateTime.UtcNow } })
        };
        _db.JobApplications.Add(app);
        await _db.SaveChangesAsync();
        return new ApplyJobResponse(IdHelper.ToExternalId(app.Id, "app"), "applied", app.AppliedAt);
    }

    public async Task<CategoriesResponse> GetCategoriesAsync()
    {
        var categories = new[]
        {
            ("Remote", 45000), ("MNC", 32000), ("Engineering", 28000),
            ("Fortune 500", 15000), ("Fresher", 22000), ("Internship", 18000), ("Software & IT", 60000)
        };
        return new CategoriesResponse(categories.Select(c => new CategoryDto(c.Item1, c.Item2)).ToList());
    }

    public async Task<SavedJobsResponse> GetSavedJobsAsync(Guid userId)
    {
        var saved = await _db.SavedJobs.Include(s => s.Job).ThenInclude(j => j.Company)
            .Include(s => s.Job).ThenInclude(j => j.Recruiter)
            .Where(s => s.UserId == userId).ToListAsync();
        return new SavedJobsResponse(saved.Count, saved.Select(s => new SavedJobDto(
            IdHelper.ToExternalId(s.JobId, "j"), s.Job.Title,
            s.Job.Company?.Name ?? s.Job.Recruiter.CompanyName, s.Job.Location, s.SavedAt)).ToList());
    }

    public async Task<MessageResponse> SaveJobAsync(Guid userId, Guid jobId)
    {
        if (!await _db.SavedJobs.AnyAsync(s => s.UserId == userId && s.JobId == jobId))
        {
            _db.SavedJobs.Add(new SavedJob { UserId = userId, JobId = jobId });
            await _db.SaveChangesAsync();
        }
        return new MessageResponse("Job saved successfully");
    }

    public async Task<MessageResponse> UnsaveJobAsync(Guid userId, Guid jobId)
    {
        var saved = await _db.SavedJobs.FirstOrDefaultAsync(s => s.UserId == userId && s.JobId == jobId);
        if (saved != null) { _db.SavedJobs.Remove(saved); await _db.SaveChangesAsync(); }
        return new MessageResponse("Job removed from saved");
    }

    public async Task<JobAlertsResponse> GetAlertsAsync(Guid userId)
    {
        var alerts = await _db.JobAlerts.Where(a => a.UserId == userId).ToListAsync();
        return new JobAlertsResponse(alerts.Select(a => new JobAlertDto(
            IdHelper.ToExternalId(a.Id, "alert"), a.Keyword, a.Location,
            a.Frequency.ToString().ToLowerInvariant(), a.CreatedAt)).ToList());
    }

    public async Task<CreateAlertResponse> CreateAlertAsync(Guid userId, CreateAlertRequest req)
    {
        var alert = new JobAlert
        {
            UserId = userId,
            Keyword = req.Keyword,
            Location = req.Location,
            Frequency = Enum.Parse<AlertFrequency>(req.Frequency, true)
        };
        _db.JobAlerts.Add(alert);
        await _db.SaveChangesAsync();
        return new CreateAlertResponse(IdHelper.ToExternalId(alert.Id, "alert"), "Job alert created");
    }

    public async Task<MessageResponse> DeleteAlertAsync(Guid userId, Guid alertId)
    {
        var alert = await _db.JobAlerts.FirstOrDefaultAsync(a => a.Id == alertId && a.UserId == userId)
            ?? throw new KeyNotFoundException();
        _db.JobAlerts.Remove(alert);
        await _db.SaveChangesAsync();
        return new MessageResponse("Alert deleted");
    }

    private static JobListItemDto MapListItem(Job j) => new(
        IdHelper.ToExternalId(j.Id, "j"), j.Title,
        j.Company?.Name ?? j.Recruiter?.CompanyName ?? "Unknown",
        j.Company?.Rating, j.Location,
        new SalaryDto(j.SalaryMin, j.SalaryMax, j.SalaryCurrency),
        $"{j.ExperienceMin}-{j.ExperienceMax} years",
        j.ApplyType == ApplyType.EasyApply ? "easy_apply" : "website_apply",
        JsonHelper.DeserializeList(j.TagsJson), j.PostedAt);

    private static JobDetailDto MapDetail(Job j) => new(
        IdHelper.ToExternalId(j.Id, "j"), j.Title,
        j.Company?.Name ?? j.Recruiter.CompanyName,
        j.Company?.Rating ?? 0, j.Company?.ReviewCount ?? 0,
        j.Description, JsonHelper.DeserializeList(j.SkillsJson),
        $"{j.ExperienceMin}-{j.ExperienceMax} years",
        new SalaryDto(j.SalaryMin, j.SalaryMax, j.SalaryCurrency),
        j.Location, j.JobType.ToString().ToLowerInvariant(),
        j.ApplyType == ApplyType.EasyApply ? "easy_apply" : "website_apply",
        j.ApplyUrl, j.PostedAt, j.Deadline,
        new RecruiterSummaryDto(IdHelper.ToExternalId(j.RecruiterId, "r"), j.Recruiter.CompanyName));
}
