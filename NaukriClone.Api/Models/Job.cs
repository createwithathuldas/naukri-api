using NaukriClone.Api.Enums;

namespace NaukriClone.Api.Models;

public class Job : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SkillsJson { get; set; } = "[]";
    public int ExperienceMin { get; set; }
    public int ExperienceMax { get; set; }
    public string Location { get; set; } = string.Empty;
    public decimal SalaryMin { get; set; }
    public decimal SalaryMax { get; set; }
    public string SalaryCurrency { get; set; } = "INR";
    public bool SalaryDisclosed { get; set; } = true;
    public JobType JobType { get; set; }
    public WorkMode WorkMode { get; set; }
    public ApplyType ApplyType { get; set; }
    public string? ApplyUrl { get; set; }
    public int Vacancies { get; set; } = 1;
    public DateTime? Deadline { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Active;
    public bool Flagged { get; set; }
    public string TagsJson { get; set; } = "[]";
    public string? Category { get; set; }
    public DateTime PostedAt { get; set; } = DateTime.UtcNow;

    public Guid RecruiterId { get; set; }
    public Recruiter Recruiter { get; set; } = null!;
    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }

    public ICollection<JobApplication> Applications { get; set; } = [];
    public ICollection<SavedJob> SavedByUsers { get; set; } = [];
}
