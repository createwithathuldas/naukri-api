namespace NaukriClone.Api.DTOs;

public record ApplicationListItemDto(
    string Id,
    string JobId,
    string Title,
    string Company,
    string Status,
    DateTime AppliedAt
);

public record ApplicationsListResponse(int Total, List<ApplicationListItemDto> Applications);

public record StatusHistoryItemDto(string Status, DateTime Timestamp);

public record ApplicationDetailDto(
    string Id,
    string JobId,
    string JobTitle,
    string Company,
    string Status,
    DateTime AppliedAt,
    List<StatusHistoryItemDto> StatusHistory,
    string? ResumeSubmitted,
    string? CoverNote
);

public record JobInviteDto(
    string JobId,
    string Title,
    string Company,
    string InviteMessage,
    string? Location,
    string? Date,
    DateTime SentAt
);

public record JobInvitesResponse(int Total, List<JobInviteDto> Invites);

public record ApplicationStatusSummaryDto(int Applied, int Shortlisted, int Interview, int Offered, int Rejected);
