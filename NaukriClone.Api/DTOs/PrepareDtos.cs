namespace NaukriClone.Api.DTOs;

public record HiringCompanyDto(string Name, string? LogoUrl);

public record CareerRoleDto(
    string Id,
    string Title,
    List<string> Industries,
    decimal AvgSalaryLPA,
    List<string> KeySkills,
    List<HiringCompanyDto> HiringCompanies,
    string Popularity
);

public record RolesenseResponse(List<CareerRoleDto> Roles);

public record ReadinessTestRequest(string RoleId);

public record TestQuestionDto(string Id, string Text, string Type, List<string> Options);

public record ReadinessTestResponse(
    string TestId,
    string Role,
    List<TestQuestionDto> Questions,
    int TotalQuestions,
    int DurationMins
);

public record NcatStartRequest(string AttemptType);

public record NcatSectionDto(string Name, int Questions, int DurationMins);

public record NcatStartResponse(string TestId, List<NcatSectionDto> Sections, int TotalDurationMins);

public record NcatAnswerDto(string QuestionId, string Answer);

public record NcatSubmitRequest(string TestId, List<NcatAnswerDto> Answers, int TimeTakenSecs);

public record NcatSubmitResponse(
    string TestId,
    int TotalScore,
    Dictionary<string, int> SectionScores,
    List<string> Strengths,
    List<string> Improvements,
    decimal Percentile
);

public record WebinarSpeakerDto(string Name, string? Role);

public record WebinarDto(
    string Id,
    string Title,
    List<string> Tags,
    WebinarSpeakerDto Speaker,
    string Date,
    string? Day,
    string? Time,
    string? RecordingUrl,
    string Status
);

public record ExpertSpeakResponse(List<WebinarDto> Webinars);

public record InterviewQaListItemDto(string Id, string Question, int ReadTimeMins, int Views);
public record InterviewQaListResponse(List<InterviewQaListItemDto> Questions);

public record InterviewQaDetailDto(
    string Id,
    string Question,
    string? PersonalizedAnswer,
    List<string> AlternateAnswers,
    List<string> Tips,
    int Views
);

public record CareerArticleDto(
    string Id,
    string Title,
    int ReadTimeMins,
    int Views,
    int Likes,
    string Type,
    string? ThumbnailUrl,
    List<string> Tags,
    string PublishedAt
);

public record CareerGuidanceResponse(List<CareerArticleDto> Articles);
