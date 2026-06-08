namespace NaukriClone.Api.DTOs;

public record AdminUserDto(
    string Id,
    string Name,
    string Email,
    string Role,
    string Status,
    DateTime JoinedAt,
    DateTime? LastActive
);

public record AdminUsersListResponse(int Total, List<AdminUserDto> Users);

public record UpdateUserStatusRequest(string Status, string? Reason);
public record UpdateUserStatusResponse(string UserId, string Status, string Message);

public record AdminJobDto(
    string Id,
    string Title,
    string RecruiterCompany,
    string Status,
    int Applicants,
    DateTime PostedAt,
    bool Flagged
);

public record AdminJobsListResponse(int Total, List<AdminJobDto> Jobs);

public record UpdateJobStatusRequest(string Status, string? Reason);
public record UpdateJobStatusResponse(string JobId, string Status, string Message);

public record AdminAnalyticsDto(
    string Period,
    int TotalUsers,
    int NewUsersThisPeriod,
    int TotalRecruiters,
    int ActiveRecruiters,
    int TotalJobs,
    int ActiveJobs,
    int TotalApplications,
    int ApplicationsThisPeriod,
    int ContestParticipants,
    List<string> TopRoles,
    List<string> TopLocations
);
