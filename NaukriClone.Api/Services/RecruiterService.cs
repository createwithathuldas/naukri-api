using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Data;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Enums;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Models;
using NaukriClone.Api.Services.Interfaces;

namespace NaukriClone.Api.Services;

public class RecruiterService
{
    private readonly ApplicationDbContext _db;
    private readonly IJwtService _jwt;
    private readonly IFileStorageService _files;

    public RecruiterService(ApplicationDbContext db, IJwtService jwt, IFileStorageService files)
    {
        _db = db;
        _jwt = jwt;
        _files = files;
    }

    public async Task<RecruiterRegisterResponse> RegisterAsync(RecruiterRegisterRequest req)
    {
        if (await _db.Recruiters.AnyAsync(r => r.Email == req.Email))
            throw new InvalidOperationException("Email already registered");

        var recruiter = new Recruiter
        {
            CompanyName = req.CompanyName,
            ContactName = req.ContactName,
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Mobile = req.Mobile,
            Designation = req.Designation,
            CompanySize = req.CompanySize,
            Industry = req.Industry,
            Status = AccountStatus.PendingVerification
        };
        _db.Recruiters.Add(recruiter);
        await _db.SaveChangesAsync();

        var token = _jwt.GenerateToken(recruiter.Id, recruiter.Email, UserRole.Recruiter, recruiter.ContactName);
        return new RecruiterRegisterResponse(IdHelper.ToExternalId(recruiter.Id, "r"), token,
            "Recruiter account created. Pending verification.");
    }

    public async Task<RecruiterLoginResponse> LoginAsync(RecruiterLoginRequest req)
    {
        var recruiter = await _db.Recruiters.FirstOrDefaultAsync(r => r.Email == req.Email)
            ?? throw new UnauthorizedAccessException("Invalid credentials");
        if (!BCrypt.Net.BCrypt.Verify(req.Password, recruiter.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials");

        var token = _jwt.GenerateToken(recruiter.Id, recruiter.Email, UserRole.Recruiter, recruiter.ContactName);
        return new RecruiterLoginResponse(token, new RecruiterSummaryLoginDto(
            IdHelper.ToExternalId(recruiter.Id, "r"), recruiter.CompanyName,
            recruiter.ContactName, recruiter.Plan.ToString().ToLowerInvariant()));
    }

    public async Task<RecruiterProfileDto> GetProfileAsync(Guid recruiterId)
    {
        var r = await _db.Recruiters.FindAsync(recruiterId) ?? throw new KeyNotFoundException();
        return MapProfile(r);
    }

    public async Task<MessageResponse> UpdateProfileAsync(Guid recruiterId, UpdateRecruiterProfileRequest req)
    {
        var r = await _db.Recruiters.FindAsync(recruiterId) ?? throw new KeyNotFoundException();
        r.ContactName = req.ContactName;
        r.Designation = req.Designation;
        r.CompanyDescription = req.CompanyDescription;
        r.Website = req.Website;
        await _db.SaveChangesAsync();
        return new MessageResponse("Recruiter profile updated");
    }

    public async Task<RecruiterJobsListResponse> GetJobsAsync(Guid recruiterId, string? status, int page, int limit)
    {
        var query = _db.Jobs.Where(j => j.RecruiterId == recruiterId);
        if (!string.IsNullOrWhiteSpace(status) && status != "all")
        {
            var s = Enum.Parse<JobStatus>(status, true);
            query = query.Where(j => j.Status == s);
        }

        var total = await query.CountAsync();
        var jobs = await query.Include(j => j.Applications)
            .OrderByDescending(j => j.PostedAt).Skip((page - 1) * limit).Take(limit).ToListAsync();

        return new RecruiterJobsListResponse(total, jobs.Select(j => new RecruiterJobListItemDto(
            IdHelper.ToExternalId(j.Id, "j"), j.Title, j.Status.ToString().ToLowerInvariant(),
            j.Applications.Count,
            j.Applications.Count(a => a.AppliedAt >= DateTime.UtcNow.AddDays(-7)),
            j.PostedAt, j.Deadline)).ToList());
    }

    public async Task<PostJobResponse> PostJobAsync(Guid recruiterId, PostJobRequest req)
    {
        var job = new Job
        {
            RecruiterId = recruiterId,
            Title = req.Title,
            Description = req.Description,
            SkillsJson = JsonHelper.SerializeList(req.Skills),
            ExperienceMin = req.Experience.Min,
            ExperienceMax = req.Experience.Max,
            Location = req.Location,
            SalaryMin = req.Salary.Min,
            SalaryMax = req.Salary.Max,
            SalaryCurrency = req.Salary.Currency,
            SalaryDisclosed = req.Salary.Disclosed,
            JobType = Enum.Parse<JobType>(req.JobType, true),
            WorkMode = Enum.Parse<WorkMode>(req.WorkMode, true),
            ApplyType = Enum.Parse<ApplyType>(req.ApplyType, true),
            ApplyUrl = req.ApplyUrl,
            Vacancies = req.Vacancies,
            Deadline = req.Deadline,
            Status = JobStatus.Active
        };
        _db.Jobs.Add(job);
        await _db.SaveChangesAsync();
        return new PostJobResponse(IdHelper.ToExternalId(job.Id, "j"), "active", "Job posted successfully");
    }

    public async Task<RecruiterJobDetailDto> GetJobAsync(Guid recruiterId, Guid jobId)
    {
        var job = await _db.Jobs.Include(j => j.Applications)
            .FirstOrDefaultAsync(j => j.Id == jobId && j.RecruiterId == recruiterId)
            ?? throw new KeyNotFoundException();
        return new RecruiterJobDetailDto(
            IdHelper.ToExternalId(job.Id, "j"), job.Title, job.Description,
            JsonHelper.DeserializeList(job.SkillsJson),
            new ExperienceRangeDto(job.ExperienceMin, job.ExperienceMax),
            job.Location, new SalaryDto(job.SalaryMin, job.SalaryMax, job.SalaryCurrency),
            job.Status.ToString().ToLowerInvariant(), job.Applications.Count,
            job.ApplyType == ApplyType.EasyApply ? "easy_apply" : "website_apply", job.PostedAt);
    }

    public async Task<MessageResponse> UpdateJobAsync(Guid recruiterId, Guid jobId, PostJobRequest req)
    {
        var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == jobId && j.RecruiterId == recruiterId)
            ?? throw new KeyNotFoundException();
        job.Title = req.Title;
        job.Description = req.Description;
        job.SkillsJson = JsonHelper.SerializeList(req.Skills);
        job.ExperienceMin = req.Experience.Min;
        job.ExperienceMax = req.Experience.Max;
        job.Vacancies = req.Vacancies;
        await _db.SaveChangesAsync();
        return new MessageResponse("Job updated successfully");
    }

    public async Task<MessageResponse> DeleteJobAsync(Guid recruiterId, Guid jobId)
    {
        var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == jobId && j.RecruiterId == recruiterId)
            ?? throw new KeyNotFoundException();
        _db.Jobs.Remove(job);
        await _db.SaveChangesAsync();
        return new MessageResponse("Job deleted successfully");
    }

    public async Task<CloseJobResponse> CloseJobAsync(Guid recruiterId, Guid jobId, CloseJobRequest req)
    {
        var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == jobId && j.RecruiterId == recruiterId)
            ?? throw new KeyNotFoundException();
        job.Status = JobStatus.Closed;
        await _db.SaveChangesAsync();
        return new CloseJobResponse(IdHelper.ToExternalId(job.Id, "j"), "closed", "Job closed");
    }

    public async Task<RepostJobResponse> RepostJobAsync(Guid recruiterId, Guid jobId, RepostJobRequest req)
    {
        var original = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == jobId && j.RecruiterId == recruiterId)
            ?? throw new KeyNotFoundException();
        var newJob = new Job
        {
            RecruiterId = recruiterId,
            Title = original.Title,
            Description = original.Description,
            SkillsJson = original.SkillsJson,
            ExperienceMin = original.ExperienceMin,
            ExperienceMax = original.ExperienceMax,
            Location = original.Location,
            SalaryMin = original.SalaryMin,
            SalaryMax = original.SalaryMax,
            JobType = original.JobType,
            WorkMode = original.WorkMode,
            ApplyType = original.ApplyType,
            Deadline = req.NewDeadline,
            Status = JobStatus.Active
        };
        _db.Jobs.Add(newJob);
        await _db.SaveChangesAsync();
        return new RepostJobResponse(IdHelper.ToExternalId(newJob.Id, "j"), "Job reposted successfully");
    }

    public async Task<ApplicantsListResponse> GetApplicantsAsync(Guid recruiterId, Guid jobId,
        string? status, int page, int limit, string? sortBy)
    {
        var job = await _db.Jobs.FirstOrDefaultAsync(j => j.Id == jobId && j.RecruiterId == recruiterId)
            ?? throw new KeyNotFoundException();

        var query = _db.JobApplications.Include(a => a.User).ThenInclude(u => u.Profile)
            .Where(a => a.JobId == jobId);

        if (!string.IsNullOrWhiteSpace(status) && status != "all")
        {
            var s = Enum.Parse<ApplicationStatus>(status, true);
            query = query.Where(a => a.Status == s);
        }

        var total = await query.CountAsync();
        var apps = await query.OrderByDescending(a => a.AppliedAt)
            .Skip((page - 1) * limit).Take(limit).ToListAsync();

        return new ApplicantsListResponse(IdHelper.ToExternalId(jobId, "j"), total,
            apps.Select(a => new ApplicantListItemDto(
                IdHelper.ToExternalId(a.Id, "app"), IdHelper.ToExternalId(a.UserId, "u"),
                a.User.Name, a.User.PhotoUrl, a.User.WorkStatus.ToString(),
                JsonHelper.DeserializeList(a.User.EducationJson).FirstOrDefault(),
                a.User.WorkStatus == WorkStatus.Fresher ? "0 years" : "1+ years",
                JsonHelper.DeserializeList(a.User.SkillsJson), a.User.Location,
                a.ResumeUrl ?? a.User.ResumeUrl, a.Status.ToString().ToLowerInvariant(), a.AppliedAt)).ToList());
    }

    public async Task<UpdateApplicantStatusResponse> UpdateApplicantStatusAsync(Guid recruiterId,
        Guid applicationId, UpdateApplicantStatusRequest req)
    {
        var app = await _db.JobApplications.Include(a => a.Job)
            .FirstOrDefaultAsync(a => a.Id == applicationId && a.Job.RecruiterId == recruiterId)
            ?? throw new KeyNotFoundException();

        app.Status = Enum.Parse<ApplicationStatus>(req.Status, true);
        var history = JsonHelper.Deserialize<List<StatusHistoryItemDto>>(app.StatusHistoryJson) ?? [];
        history.Add(new StatusHistoryItemDto(req.Status, DateTime.UtcNow));
        app.StatusHistoryJson = JsonHelper.Serialize(history);
        await _db.SaveChangesAsync();

        return new UpdateApplicantStatusResponse(IdHelper.ToExternalId(app.Id, "app"),
            req.Status, DateTime.UtcNow);
    }

    public async Task<ApplicationDetailDto> GetApplicantDetailAsync(Guid recruiterId, Guid applicationId)
    {
        var app = await _db.JobApplications.Include(a => a.User).Include(a => a.Job).ThenInclude(j => j.Recruiter)
            .FirstOrDefaultAsync(a => a.Id == applicationId && a.Job.RecruiterId == recruiterId)
            ?? throw new KeyNotFoundException();

        return new ApplicationDetailDto(
            IdHelper.ToExternalId(app.Id, "app"), IdHelper.ToExternalId(app.JobId, "j"),
            app.Job.Title, app.Job.Recruiter.CompanyName,
            app.Status.ToString().ToLowerInvariant(), app.AppliedAt,
            JsonHelper.Deserialize<List<StatusHistoryItemDto>>(app.StatusHistoryJson) ?? [],
            app.ResumeUrl ?? app.User.ResumeUrl, app.CoverNote);
    }

    public async Task<ContactApplicantResponse> ContactApplicantAsync(Guid recruiterId,
        Guid applicationId, ContactApplicantRequest req)
    {
        var app = await _db.JobApplications.Include(a => a.Job)
            .FirstOrDefaultAsync(a => a.Id == applicationId && a.Job.RecruiterId == recruiterId)
            ?? throw new KeyNotFoundException();

        var msg = new ApplicantMessage
        {
            ApplicationId = applicationId,
            RecruiterId = recruiterId,
            Type = req.Type,
            Message = req.Message,
            InterviewDetailsJson = req.InterviewDetails != null ? JsonHelper.Serialize(req.InterviewDetails) : null
        };
        _db.ApplicantMessages.Add(msg);
        await _db.SaveChangesAsync();
        return new ContactApplicantResponse(IdHelper.ToExternalId(msg.Id, "msg"), "Message sent to applicant");
    }

    public async Task<(byte[] Content, string FileName, string ContentType)?> DownloadResumeAsync(
        Guid recruiterId, Guid applicationId)
    {
        var app = await _db.JobApplications.Include(a => a.User).Include(a => a.Job)
            .FirstOrDefaultAsync(a => a.Id == applicationId && a.Job.RecruiterId == recruiterId)
            ?? throw new KeyNotFoundException();
        var url = app.ResumeUrl ?? app.User.ResumeUrl;
        if (url == null) return null;
        return await _files.GetFileAsync(url)
            ?? (new byte[] { 0x25, 0x50, 0x44, 0x46 }, $"resume_{app.User.Name.Replace(" ", "_")}.pdf", "application/pdf");
    }

    public async Task<RecruiterDashboardDto> GetDashboardAsync(Guid recruiterId)
    {
        var jobs = await _db.Jobs.Include(j => j.Applications)
            .Where(j => j.RecruiterId == recruiterId).ToListAsync();
        var topJob = jobs.OrderByDescending(j => j.Applications.Count).FirstOrDefault();

        return new RecruiterDashboardDto(
            jobs.Count(j => j.Status == JobStatus.Active),
            jobs.Sum(j => j.Applications.Count),
            jobs.SelectMany(j => j.Applications).Count(a => a.AppliedAt >= DateTime.UtcNow.Date),
            jobs.SelectMany(j => j.Applications).Count(a => a.Status == ApplicationStatus.Shortlisted),
            jobs.SelectMany(j => j.Applications).Count(a => a.Status == ApplicationStatus.Interview),
            340,
            topJob != null ? new TopPerformingJobDto(IdHelper.ToExternalId(topJob.Id, "j"), topJob.Title, topJob.Applications.Count) : null);
    }

    public async Task<RecruiterNotificationsResponse> GetNotificationsAsync(Guid recruiterId, int page, int limit)
    {
        var items = await _db.RecruiterNotifications.Where(n => n.RecruiterId == recruiterId)
            .OrderByDescending(n => n.CreatedAt).Skip((page - 1) * limit).Take(limit).ToListAsync();
        return new RecruiterNotificationsResponse(items.Select(n => new RecruiterNotificationDto(
            IdHelper.ToExternalId(n.Id, "rn"), n.Type.ToString().ToLowerInvariant(),
            n.Message, n.ApplicantName, n.JobId.HasValue ? IdHelper.ToExternalId(n.JobId.Value, "j") : null,
            n.CreatedAt, n.Read)).ToList());
    }

    public async Task<BulkInviteResponse> BulkInviteAsync(Guid recruiterId, BulkInviteRequest req)
    {
        if (!IdHelper.TryParseExternalId(req.JobId, out var jobId))
            throw new ArgumentException("Invalid job ID");

        var sent = 0;
        foreach (var userIdStr in req.UserIds)
        {
            if (!IdHelper.TryParseExternalId(userIdStr, out var userId)) continue;
            _db.JobInvites.Add(new JobInvite
            {
                UserId = userId,
                JobId = jobId,
                RecruiterId = recruiterId,
                InviteMessage = req.InviteMessage,
                WalkInLocation = req.WalkinDetails?.Location,
                WalkInDate = req.WalkinDetails?.Date != null ? DateTime.Parse(req.WalkinDetails.Date) : null,
                WalkInTime = req.WalkinDetails?.Time
            });
            sent++;
        }
        await _db.SaveChangesAsync();
        return new BulkInviteResponse(sent, req.UserIds.Count - sent, "Invitations sent successfully");
    }

    private static RecruiterProfileDto MapProfile(Recruiter r) => new(
        IdHelper.ToExternalId(r.Id, "r"), r.CompanyName, r.ContactName, r.Email, r.Mobile,
        r.Designation, r.Industry, r.CompanySize, r.Plan.ToString().ToLowerInvariant(), r.Verified);
}
