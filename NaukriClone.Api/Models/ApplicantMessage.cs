namespace NaukriClone.Api.Models;

public class ApplicantMessage : BaseEntity
{
    public Guid ApplicationId { get; set; }
    public JobApplication Application { get; set; } = null!;
    public Guid RecruiterId { get; set; }
    public Recruiter Recruiter { get; set; } = null!;
    public string Type { get; set; } = "message";
    public string Message { get; set; } = string.Empty;
    public string? InterviewDetailsJson { get; set; }
}
