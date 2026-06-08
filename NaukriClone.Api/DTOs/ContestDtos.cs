namespace NaukriClone.Api.DTOs;

public record ContestListItemDto(
    string Id,
    string Name,
    string Type,
    int Rounds,
    int DurationMins,
    string Date,
    string Participation,
    List<string> Tags,
    int Enrolled,
    DateTime RegistrationDeadline,
    string Status,
    decimal? Prize
);

public record ContestsListResponse(int Total, List<ContestListItemDto> Contests);

public record ContestPrizesDto(decimal? First, bool Certificates);

public record ContestDetailDto(
    string Id,
    string Name,
    string Type,
    string? Organizer,
    string? Description,
    int Rounds,
    int DurationMins,
    string Date,
    string Participation,
    List<string> Tags,
    int Enrolled,
    DateTime RegistrationDeadline,
    string Status,
    ContestPrizesDto Prizes
);

public record EnrollContestResponse(string EnrollmentId, string ContestId, string Message);

public record EnrolledContestDto(string ContestId, string Name, DateTime EnrolledAt, string Status);
public record EnrolledContestsResponse(List<EnrolledContestDto> Contests);

public record ContestResultDto(
    string ContestId,
    string Name,
    int Rank,
    decimal Score,
    int TotalParticipants,
    decimal Percentile,
    string? CertificateUrl
);

public record CompletedContestDto(string Id, string Name, DateTime CompletedAt, string Status);
public record CompletedContestsResponse(List<CompletedContestDto> Contests);
