namespace NaukriClone.Api.Models;

public class UserProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public int CompletionPct { get; set; }
    public int SearchAppearances { get; set; }
    public int RecruiterActions { get; set; }
    public int ProfileViews { get; set; }
    public int ResumeDownloads { get; set; }
    public string ExperienceJson { get; set; } = "[]";
    public string ProjectsJson { get; set; } = "[]";
}
