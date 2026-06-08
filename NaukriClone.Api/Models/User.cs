using NaukriClone.Api.Enums;

namespace NaukriClone.Api.Models;

public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public WorkStatus WorkStatus { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public string? PhotoUrl { get; set; }
    public string? ResumeUrl { get; set; }
    public string? Bio { get; set; }
    public string? Location { get; set; }
    public string SkillsJson { get; set; } = "[]";
    public string LanguagesJson { get; set; } = "[]";
    public string EducationJson { get; set; } = "[]";
    public string? GoogleId { get; set; }
    public bool MarketingConsent { get; set; }
    public DateTime? LastActiveAt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }

    public UserProfile? Profile { get; set; }
    public ICollection<JobApplication> Applications { get; set; } = [];
    public ICollection<SavedJob> SavedJobs { get; set; } = [];
    public ICollection<JobAlert> JobAlerts { get; set; } = [];
    public ICollection<ContestEnrollment> ContestEnrollments { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
}
