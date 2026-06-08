using NaukriClone.Api.Enums;

namespace NaukriClone.Api.Models;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public NotificationType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Source { get; set; }
    public bool Read { get; set; }
}
