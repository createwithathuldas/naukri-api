using NaukriClone.Api.Enums;

namespace NaukriClone.Api.Models;

public class JobAlert : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Keyword { get; set; } = string.Empty;
    public string? Location { get; set; }
    public AlertFrequency Frequency { get; set; } = AlertFrequency.Daily;
}
