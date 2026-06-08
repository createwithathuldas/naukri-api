namespace NaukriClone.Api.Models;

public class Company : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public decimal Rating { get; set; }
    public int ReviewCount { get; set; }
    public string? Description { get; set; }
    public string TagsJson { get; set; } = "[]";
    public string? Industry { get; set; }
}
