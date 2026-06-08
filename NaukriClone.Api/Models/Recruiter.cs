using NaukriClone.Api.Enums;

namespace NaukriClone.Api.Models;

public class Recruiter : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string? Designation { get; set; }
    public string? CompanySize { get; set; }
    public string? Industry { get; set; }
    public string? CompanyDescription { get; set; }
    public string? Website { get; set; }
    public RecruiterPlan Plan { get; set; } = RecruiterPlan.Basic;
    public bool Verified { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.PendingVerification;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }

    public ICollection<Job> Jobs { get; set; } = [];
    public ICollection<RecruiterNotification> Notifications { get; set; } = [];
}
