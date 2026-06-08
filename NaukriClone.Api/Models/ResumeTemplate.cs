namespace NaukriClone.Api.Models;

public class ResumeTemplate : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Style { get; set; } = "modern";
    public string PreviewUrl { get; set; } = string.Empty;
    public int DownloadCount { get; set; }
}
