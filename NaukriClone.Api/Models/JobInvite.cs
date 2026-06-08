namespace NaukriClone.Api.Models;

public class JobInvite : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid JobId { get; set; }
    public Job Job { get; set; } = null!;
    public Guid RecruiterId { get; set; }
    public Recruiter Recruiter { get; set; } = null!;
    public string InviteMessage { get; set; } = string.Empty;
    public string? WalkInLocation { get; set; }
    public DateTime? WalkInDate { get; set; }
    public string? WalkInTime { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
