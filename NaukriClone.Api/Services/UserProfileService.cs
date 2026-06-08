using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Data;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Helpers;
using NaukriClone.Api.Services.Interfaces;

namespace NaukriClone.Api.Services;

public class UserProfileService
{
    private readonly ApplicationDbContext _db;
    private readonly IFileStorageService _files;

    public UserProfileService(ApplicationDbContext db, IFileStorageService files)
    {
        _db = db;
        _files = files;
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId)
    {
        var user = await _db.Users.Include(u => u.Profile)
            .FirstAsync(u => u.Id == userId);

        return MapProfile(user);
    }

    public async Task<UpdateProfileResponse> UpdateProfileAsync(Guid userId, UpdateProfileRequest req)
    {
        var user = await _db.Users.Include(u => u.Profile).FirstAsync(u => u.Id == userId);
        user.Name = req.Name;
        user.Mobile = req.Mobile;
        user.Bio = req.Bio;
        user.SkillsJson = JsonHelper.SerializeList(req.Skills);
        user.EducationJson = JsonHelper.Serialize(req.Education);
        user.LanguagesJson = JsonHelper.SerializeList(req.Languages ?? []);
        user.Location = req.Location;
        user.UpdatedAt = DateTime.UtcNow;

        var pct = CalculateCompletion(user);
        if (user.Profile == null)
        {
            user.Profile = new Models.UserProfile { UserId = userId, CompletionPct = pct };
            _db.UserProfiles.Add(user.Profile);
        }
        else user.Profile.CompletionPct = pct;

        await _db.SaveChangesAsync();
        return new UpdateProfileResponse("Profile updated successfully", pct);
    }

    public async Task<PhotoUploadResponse> UploadPhotoAsync(Guid userId, IFormFile photo)
    {
        var user = await _db.Users.FindAsync(userId) ?? throw new KeyNotFoundException();
        user.PhotoUrl = await _files.SaveFileAsync(photo, "photos");
        await _db.SaveChangesAsync();
        return new PhotoUploadResponse(user.PhotoUrl);
    }

    public async Task<ResumeUploadResponse> UploadResumeAsync(Guid userId, IFormFile resume)
    {
        var user = await _db.Users.FindAsync(userId) ?? throw new KeyNotFoundException();
        user.ResumeUrl = await _files.SaveFileAsync(resume, "resumes");
        await _db.SaveChangesAsync();
        return new ResumeUploadResponse(user.ResumeUrl, "Resume uploaded successfully");
    }

    public async Task<ProfilePerformanceDto> GetPerformanceAsync(Guid userId)
    {
        var profile = await _db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId)
            ?? new Models.UserProfile();
        return new ProfilePerformanceDto("Last 90 days", profile.SearchAppearances, profile.RecruiterActions,
            profile.ProfileViews, profile.ResumeDownloads);
    }

    public async Task<NotificationsListDto> GetNotificationsAsync(Guid userId, int page, int limit)
    {
        var query = _db.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * limit).Take(limit).ToListAsync();
        return new NotificationsListDto(total, items.Select(n => new NotificationDto(
            IdHelper.ToExternalId(n.Id, "n"), n.Type.ToString().ToLowerInvariant(),
            n.Message, n.Source, n.CreatedAt, n.Read)).ToList());
    }

    public async Task<MessageResponse> MarkNotificationReadAsync(Guid userId, Guid notificationId)
    {
        var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == notificationId && x.UserId == userId)
            ?? throw new KeyNotFoundException();
        n.Read = true;
        await _db.SaveChangesAsync();
        return new MessageResponse("Notification marked as read");
    }

    private static int CalculateCompletion(Models.User user)
    {
        var score = 0;
        if (!string.IsNullOrWhiteSpace(user.Name)) score += 15;
        if (!string.IsNullOrWhiteSpace(user.Email)) score += 10;
        if (!string.IsNullOrWhiteSpace(user.Mobile)) score += 10;
        if (!string.IsNullOrWhiteSpace(user.Bio)) score += 15;
        if (JsonHelper.DeserializeList(user.SkillsJson).Count > 0) score += 15;
        if (user.PhotoUrl != null) score += 15;
        if (user.ResumeUrl != null) score += 20;
        return Math.Min(score, 100);
    }

    private static UserProfileDto MapProfile(Models.User user) => new(
        IdHelper.ToExternalId(user.Id, "u"),
        user.Name, user.Email, user.Mobile,
        user.PhotoUrl, user.ResumeUrl,
        user.Profile?.CompletionPct ?? 0,
        user.WorkStatus.ToString().ToLowerInvariant(),
        JsonHelper.Deserialize<List<EducationDto>>(user.EducationJson) ?? [],
        JsonHelper.DeserializeList(user.SkillsJson),
        user.Bio
    );
}
