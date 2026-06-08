namespace NaukriClone.Api.Models;

public class InterviewQuestion : BaseEntity
{
    public string Question { get; set; } = string.Empty;
    public int ReadTimeMins { get; set; } = 1;
    public int Views { get; set; }
    public string? GenericAnswersJson { get; set; }
    public string? TipsJson { get; set; }
}
