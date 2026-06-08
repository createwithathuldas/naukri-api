namespace NaukriClone.Api.DTOs;

public record RecruiterRegisterRequest(
    string CompanyName,
    string ContactName,
    string Email,
    string Password,
    string Mobile,
    string? Designation,
    string? CompanySize,
    string? Industry
);

public record RecruiterRegisterResponse(string RecruiterId, string Token, string Message);
public record RecruiterLoginRequest(string Email, string Password);
public record RecruiterSummaryLoginDto(string Id, string CompanyName, string ContactName, string Plan);
public record RecruiterLoginResponse(string Token, RecruiterSummaryLoginDto Recruiter);

public record RecruiterProfileDto(
    string Id,
    string CompanyName,
    string ContactName,
    string Email,
    string Mobile,
    string? Designation,
    string? Industry,
    string? CompanySize,
    string Plan,
    bool Verified
);

public record UpdateRecruiterProfileRequest(
    string ContactName,
    string? Designation,
    string? CompanyDescription,
    string? Website
);

public record RecruiterJobListItemDto(
    string Id,
    string Title,
    string Status,
    int TotalApplicants,
    int NewApplicants,
    DateTime PostedAt,
    DateTime? Deadline
);

public record RecruiterJobsListResponse(int Total, List<RecruiterJobListItemDto> Jobs);

public record RecruiterSalaryDto(decimal Min, decimal Max, string Currency, bool Disclosed);

public record PostJobRequest(
    string Title,
    string Description,
    List<string> Skills,
    ExperienceRangeDto Experience,
    string Location,
    RecruiterSalaryDto Salary,
    string JobType,
    string WorkMode,
    string ApplyType,
    string? ApplyUrl,
    int Vacancies,
    DateTime? Deadline
);

public record PostJobResponse(string JobId, string Status, string Message);

public record RecruiterJobDetailDto(
    string Id,
    string Title,
    string Description,
    List<string> Skills,
    ExperienceRangeDto Experience,
    string Location,
    SalaryDto Salary,
    string Status,
    int TotalApplicants,
    string ApplyType,
    DateTime PostedAt
);

public record CloseJobRequest(string? Reason);
public record CloseJobResponse(string JobId, string Status, string Message);
public record RepostJobRequest(DateTime NewDeadline);
public record RepostJobResponse(string NewJobId, string Message);

public record ApplicantListItemDto(
    string ApplicationId,
    string UserId,
    string Name,
    string? Photo,
    string? CurrentRole,
    string? Education,
    string Experience,
    List<string> Skills,
    string? Location,
    string? ResumeUrl,
    string Status,
    DateTime AppliedAt
);

public record ApplicantsListResponse(string JobId, int Total, List<ApplicantListItemDto> Applicants);

public record UpdateApplicantStatusRequest(string Status, string? Note);
public record UpdateApplicantStatusResponse(string ApplicationId, string Status, DateTime UpdatedAt);

public record InterviewDetailsDto(string? Date, string? Time, string? Mode, string? Location);

public record ContactApplicantRequest(string Type, string Message, InterviewDetailsDto? InterviewDetails);
public record ContactApplicantResponse(string MessageId, string Message);

public record RecruiterDashboardDto(
    int ActiveJobs,
    int TotalApplicants,
    int NewApplicationsToday,
    int Shortlisted,
    int InterviewScheduled,
    int ProfileViewsThisMonth,
    TopPerformingJobDto? TopPerformingJob
);

public record TopPerformingJobDto(string Id, string Title, int Applicants);

public record RecruiterNotificationDto(
    string Id,
    string Type,
    string Message,
    string? ApplicantName,
    string? JobId,
    DateTime Timestamp,
    bool Read
);

public record RecruiterNotificationsResponse(List<RecruiterNotificationDto> Notifications);

public record BulkInviteRequest(
    List<string> UserIds,
    string JobId,
    string InviteMessage,
    WalkInDetailsDto? WalkinDetails
);

public record WalkInDetailsDto(string? Date, string? Time, string? Location);
public record BulkInviteResponse(int Sent, int Failed, string Message);
