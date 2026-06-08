using NaukriClone.Api.Enums;

namespace NaukriClone.Api.Models;

public class Contest : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public ContestType Type { get; set; }
    public string? Organizer { get; set; }
    public string? Description { get; set; }
    public int Rounds { get; set; } = 1;
    public int DurationMins { get; set; }
    public DateTime Date { get; set; }
    public string Participation { get; set; } = "individual";
    public string TagsJson { get; set; } = "[]";
    public int EnrolledCount { get; set; }
    public DateTime RegistrationDeadline { get; set; }
    public ContestStatus Status { get; set; } = ContestStatus.Upcoming;
    public decimal? PrizeFirst { get; set; }
    public bool Certificates { get; set; }

    public ICollection<ContestEnrollment> Enrollments { get; set; } = [];
}
