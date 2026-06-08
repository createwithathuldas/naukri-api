namespace NaukriClone.Api.DTOs;

public record SalaryDto(decimal Min, decimal Max, string Currency);

public record JobListItemDto(
    string Id,
    string Title,
    string Company,
    decimal? Rating,
    string Location,
    SalaryDto? Salary,
    string Exp,
    string ApplyType,
    List<string> Tags,
    DateTime PostedAt
);

public record JobSearchResponse(int Total, int Page, int Limit, List<JobListItemDto> Jobs);

public record JobDetailDto(
    string Id,
    string Title,
    string Company,
    decimal CompanyRating,
    int CompanyReviews,
    string Description,
    List<string> Skills,
    string Exp,
    SalaryDto Salary,
    string Location,
    string JobType,
    string ApplyType,
    string? ApplyUrl,
    DateTime PostedAt,
    DateTime? Deadline,
    RecruiterSummaryDto Recruiter
);

public record RecruiterSummaryDto(string Id, string CompanyName);

public record RecommendedJobsResponse(string Tab, int Total, List<JobListItemDto> Jobs);

public record ApplyJobRequest(string? ResumeUrl, string? CoverNote);
public record ApplyJobResponse(string ApplicationId, string Status, DateTime AppliedAt);

public record CategoryDto(string Name, int Count);
public record CategoriesResponse(List<CategoryDto> Categories);

public record SavedJobDto(string Id, string Title, string Company, string Location, DateTime SavedAt);
public record SavedJobsResponse(int Total, List<SavedJobDto> SavedJobs);

public record JobAlertDto(string Id, string Keyword, string? Location, string Frequency, DateTime CreatedAt);
public record JobAlertsResponse(List<JobAlertDto> Alerts);
public record CreateAlertRequest(string Keyword, string? Location, string Frequency);
public record CreateAlertResponse(string AlertId, string Message);

public record ExperienceRangeDto(int Min, int Max);
