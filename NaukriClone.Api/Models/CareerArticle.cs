using NaukriClone.Api.Enums;

namespace NaukriClone.Api.Models;

public class CareerArticle : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int ReadTimeMins { get; set; }
    public int Views { get; set; }
    public int Likes { get; set; }
    public string Type { get; set; } = "article";
    public string? ThumbnailUrl { get; set; }
    public string TagsJson { get; set; } = "[]";
    public CareerGuidanceCategory Category { get; set; }
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
}
