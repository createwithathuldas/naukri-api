namespace NaukriClone.Api.Models;

public class CareerRole : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string IndustriesJson { get; set; } = "[]";
    public decimal AvgSalaryLPA { get; set; }
    public string KeySkillsJson { get; set; } = "[]";
    public string HiringCompaniesJson { get; set; } = "[]";
    public string Popularity { get; set; } = "medium";
    public string DegreesJson { get; set; } = "[]";
}
