using NaukriClone.Api.Enums;

namespace NaukriClone.Api.Models;

public class JobApplication : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid JobId { get; set; }
    public Job Job { get; set; } = null!;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;
    public string? ResumeUrl { get; set; }
    public string? CoverNote { get; set; }
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public string StatusHistoryJson { get; set; } = "[]";
}
