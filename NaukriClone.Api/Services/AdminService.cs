using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Data;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Enums;
using NaukriClone.Api.Helpers;

namespace NaukriClone.Api.Services;

public class AdminService
{
    private readonly ApplicationDbContext _db;

    public AdminService(ApplicationDbContext db) => _db = db;

    public async Task<AdminUsersListResponse> GetUsersAsync(string? role, string? status, int page, int limit)
    {
        var users = await _db.Users.ToListAsync();
        var recruiters = await _db.Recruiters.ToListAsync();

        var combined = users.Select(u => new AdminUserDto(
            IdHelper.ToExternalId(u.Id, "u"), u.Name, u.Email, u.Role.ToString().ToLowerInvariant(),
            u.Status.ToString().ToLowerInvariant(), u.CreatedAt, u.LastActiveAt)).ToList();

        combined.AddRange(recruiters.Select(r => new AdminUserDto(
            IdHelper.ToExternalId(r.Id, "r"), r.ContactName, r.Email, "recruiter",
            r.Status.ToString().ToLowerInvariant(), r.CreatedAt, null)));

        if (!string.IsNullOrWhiteSpace(role) && role != "all")
            combined = combined.Where(u => u.Role == role).ToList();

        if (!string.IsNullOrWhiteSpace(status))
            combined = combined.Where(u => u.Status == status).ToList();

        var total = combined.Count;
        var paged = combined.Skip((page - 1) * limit).Take(limit).ToList();
        return new AdminUsersListResponse(total, paged);
    }

    public async Task<UpdateUserStatusResponse> UpdateUserStatusAsync(Guid userId, UpdateUserStatusRequest req)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user != null)
        {
            user.Status = Enum.Parse<AccountStatus>(req.Status, true);
            await _db.SaveChangesAsync();
            return new UpdateUserStatusResponse(IdHelper.ToExternalId(userId, "u"), req.Status, "User status updated");
        }

        var recruiter = await _db.Recruiters.FindAsync(userId)
            ?? throw new KeyNotFoundException();
        recruiter.Status = Enum.Parse<AccountStatus>(req.Status, true);
        await _db.SaveChangesAsync();
        return new UpdateUserStatusResponse(IdHelper.ToExternalId(userId, "r"), req.Status, "User status updated");
    }

    public async Task<AdminJobsListResponse> GetJobsAsync(string? status, int page, int limit)
    {
        var query = _db.Jobs.Include(j => j.Recruiter).Include(j => j.Applications).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status) && status != "all")
        {
            var s = Enum.Parse<JobStatus>(status, true);
            query = query.Where(j => j.Status == s);
        }

        var total = await query.CountAsync();
        var jobs = await query.OrderByDescending(j => j.PostedAt)
            .Skip((page - 1) * limit).Take(limit).ToListAsync();

        return new AdminJobsListResponse(total, jobs.Select(j => new AdminJobDto(
            IdHelper.ToExternalId(j.Id, "j"), j.Title, j.Recruiter.CompanyName,
            j.Status.ToString().ToLowerInvariant(), j.Applications.Count,
            j.PostedAt, j.Flagged)).ToList());
    }

    public async Task<UpdateJobStatusResponse> UpdateJobStatusAsync(Guid jobId, UpdateJobStatusRequest req)
    {
        var job = await _db.Jobs.FindAsync(jobId) ?? throw new KeyNotFoundException();
        job.Status = Enum.Parse<JobStatus>(req.Status, true);
        await _db.SaveChangesAsync();
        return new UpdateJobStatusResponse(IdHelper.ToExternalId(jobId, "j"), req.Status, "Job status updated");
    }

    public async Task<AdminAnalyticsDto> GetAnalyticsAsync(string? period)
    {
        var since = period switch
        {
            "7d" => DateTime.UtcNow.AddDays(-7),
            "30d" => DateTime.UtcNow.AddDays(-30),
            "90d" => DateTime.UtcNow.AddDays(-90),
            _ => DateTime.MinValue
        };

        return new AdminAnalyticsDto(
            period ?? "30d",
            await _db.Users.CountAsync(),
            await _db.Users.CountAsync(u => u.CreatedAt >= since),
            await _db.Recruiters.CountAsync(),
            await _db.Recruiters.CountAsync(r => r.Status == AccountStatus.Active),
            await _db.Jobs.CountAsync(),
            await _db.Jobs.CountAsync(j => j.Status == JobStatus.Active),
            await _db.JobApplications.CountAsync(),
            await _db.JobApplications.CountAsync(a => a.AppliedAt >= since),
            await _db.ContestEnrollments.CountAsync(),
            new List<string> { "Software Engineer", "Data Analyst", "Business Analyst" },
            new List<string> { "Bengaluru", "Hyderabad", "Mumbai", "Chennai", "Noida" });
    }
}
