using NaukriClone.Api.Enums;

namespace NaukriClone.Api.Models;

public class RecruiterNotification : BaseEntity
{
    public Guid RecruiterId { get; set; }
    public Recruiter Recruiter { get; set; } = null!;
    public NotificationType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ApplicantName { get; set; }
    public Guid? JobId { get; set; }
    public bool Read { get; set; }
}
