namespace NaukriClone.Api.Models;

public class GeneratedResume : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid TemplateId { get; set; }
    public ResumeTemplate Template { get; set; } = null!;
    public string ResumeUrl { get; set; } = string.Empty;
    public string ProfileDataJson { get; set; } = "{}";
}
