namespace NaukriClone.Api.Models;

public class Webinar : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string TagsJson { get; set; } = "[]";
    public string SpeakerName { get; set; } = string.Empty;
    public string? SpeakerRole { get; set; }
    public DateTime Date { get; set; }
    public string? Day { get; set; }
    public string? Time { get; set; }
    public string? RecordingUrl { get; set; }
    public string Status { get; set; } = "upcoming";
}
