namespace NaukriClone.Api.Models;

public class SavedJob : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid JobId { get; set; }
    public Job Job { get; set; } = null!;
    public DateTime SavedAt { get; set; } = DateTime.UtcNow;
}
