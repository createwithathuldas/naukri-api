namespace NaukriClone.Api.DTOs;

public record EducationDto(string Degree, string Field, string Institution, int GraduationYear);

public record UserProfileDto(
    string Id,
    string Name,
    string Email,
    string Mobile,
    string? PhotoUrl,
    string? ResumeUrl,
    int CompletionPct,
    string WorkStatus,
    List<EducationDto> Education,
    List<string> Skills,
    string? Bio
);

public record UpdateProfileRequest(
    string Name,
    string Mobile,
    string? Bio,
    List<string> Skills,
    List<EducationDto> Education,
    List<string>? Languages,
    string? Location
);

public record UpdateProfileResponse(string Message, int CompletionPct);

public record PhotoUploadResponse(string PhotoUrl);
public record ResumeUploadResponse(string ResumeUrl, string Message);

public record ProfilePerformanceDto(
    string Period,
    int SearchAppearances,
    int RecruiterActions,
    int ProfileViews,
    int ResumeDownloads
);

public record NotificationDto(
    string Id,
    string Type,
    string Message,
    string? Source,
    DateTime Timestamp,
    bool Read
);

public record NotificationsListDto(int Total, List<NotificationDto> Notifications);
