namespace NaukriClone.Api.Models;

public class ContestEnrollment : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid ContestId { get; set; }
    public Contest Contest { get; set; } = null!;
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public int? Rank { get; set; }
    public decimal? Score { get; set; }
    public decimal? Percentile { get; set; }
    public string? CertificateUrl { get; set; }
}
