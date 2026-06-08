using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Data;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Enums;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Models;

namespace NaukriClone.Api.Services;

public class ContestService
{
    private readonly ApplicationDbContext _db;

    public ContestService(ApplicationDbContext db) => _db = db;

    public async Task<ContestsListResponse> GetContestsAsync(string? status)
    {
        var query = _db.Contests.AsQueryable();
        if (!string.IsNullOrWhiteSpace(status) && status != "all")
        {
            var s = Enum.Parse<ContestStatus>(status, true);
            query = query.Where(c => c.Status == s);
        }

        var contests = await query.OrderBy(c => c.Date).ToListAsync();
        return new ContestsListResponse(contests.Count, contests.Select(MapListItem).ToList());
    }

    public async Task<ContestDetailDto> GetByIdAsync(Guid id)
    {
        var c = await _db.Contests.FindAsync(id) ?? throw new KeyNotFoundException();
        return MapDetail(c);
    }

    public async Task<EnrollContestResponse> EnrollAsync(Guid userId, Guid contestId)
    {
        if (await _db.ContestEnrollments.AnyAsync(e => e.UserId == userId && e.ContestId == contestId))
            throw new InvalidOperationException("Already enrolled");

        var enrollment = new ContestEnrollment { UserId = userId, ContestId = contestId };
        _db.ContestEnrollments.Add(enrollment);

        var contest = await _db.Contests.FindAsync(contestId);
        if (contest != null) contest.EnrolledCount++;

        await _db.SaveChangesAsync();
        return new EnrollContestResponse(IdHelper.ToExternalId(enrollment.Id, "enr"),
            IdHelper.ToExternalId(contestId, "c"), "Enrolled successfully");
    }

    public async Task<EnrolledContestsResponse> GetEnrolledAsync(Guid userId)
    {
        var enrolled = await _db.ContestEnrollments.Include(e => e.Contest)
            .Where(e => e.UserId == userId).ToListAsync();
        return new EnrolledContestsResponse(enrolled.Select(e => new EnrolledContestDto(
            IdHelper.ToExternalId(e.ContestId, "c"), e.Contest.Name,
            e.EnrolledAt, e.Contest.Status.ToString().ToLowerInvariant())).ToList());
    }

    public async Task<ContestResultDto> GetResultAsync(Guid userId, Guid contestId)
    {
        var enrollment = await _db.ContestEnrollments.Include(e => e.Contest)
            .FirstOrDefaultAsync(e => e.UserId == userId && e.ContestId == contestId)
            ?? throw new KeyNotFoundException();

        return new ContestResultDto(
            IdHelper.ToExternalId(contestId, "c"), enrollment.Contest.Name,
            enrollment.Rank ?? 0, enrollment.Score ?? 0,
            enrollment.Contest.EnrolledCount, enrollment.Percentile ?? 0,
            enrollment.CertificateUrl);
    }

    public async Task<CompletedContestsResponse> GetCompletedAsync(Guid userId)
    {
        var enrolled = await _db.ContestEnrollments.Include(e => e.Contest)
            .Where(e => e.UserId == userId && e.Contest.Status == ContestStatus.Completed).ToListAsync();
        return new CompletedContestsResponse(enrolled.Select(e => new CompletedContestDto(
            IdHelper.ToExternalId(e.ContestId, "c"), e.Contest.Name,
            e.Contest.Date, "completed")).ToList());
    }

    private static ContestListItemDto MapListItem(Contest c) => new(
        IdHelper.ToExternalId(c.Id, "c"), c.Name, c.Type.ToString().ToLowerInvariant(),
        c.Rounds, c.DurationMins, c.Date.ToString("yyyy-MM-dd"), c.Participation,
        JsonHelper.DeserializeList(c.TagsJson), c.EnrolledCount,
        c.RegistrationDeadline, c.Status.ToString().ToLowerInvariant(), c.PrizeFirst);

    private static ContestDetailDto MapDetail(Contest c) => new(
        IdHelper.ToExternalId(c.Id, "c"), c.Name, c.Type.ToString().ToLowerInvariant(),
        c.Organizer, c.Description, c.Rounds, c.DurationMins,
        c.Date.ToString("yyyy-MM-dd"), c.Participation,
        JsonHelper.DeserializeList(c.TagsJson), c.EnrolledCount,
        c.RegistrationDeadline, c.Status.ToString().ToLowerInvariant(),
        new ContestPrizesDto(c.PrizeFirst, c.Certificates));
}
