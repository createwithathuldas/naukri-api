using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Data;
using NaukriClone.Api.DTOs;
using NaukriClone.Api.Enums;
using NaukriClone.Api.Helpers;

namespace NaukriClone.Api.Services;

public class PrepareService
{
    private readonly ApplicationDbContext _db;

    public PrepareService(ApplicationDbContext db) => _db = db;

    public async Task<RolesenseResponse> GetRolesenseAsync(string? degree, string? popularity)
    {
        var query = _db.CareerRoles.AsQueryable();
        if (!string.IsNullOrWhiteSpace(degree))
            query = query.Where(r => r.DegreesJson.Contains(degree, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(popularity))
            query = query.Where(r => r.Popularity == popularity);

        var roles = await query.ToListAsync();
        return new RolesenseResponse(roles.Select(r => new CareerRoleDto(
            IdHelper.ToExternalId(r.Id, "role"), r.Title,
            JsonHelper.DeserializeList(r.IndustriesJson), r.AvgSalaryLPA,
            JsonHelper.DeserializeList(r.KeySkillsJson),
            JsonHelper.Deserialize<List<HiringCompanyDto>>(r.HiringCompaniesJson) ?? [],
            r.Popularity)).ToList());
    }

    public Task<ReadinessTestResponse> StartReadinessTestAsync(Guid userId, string roleId) =>
        Task.FromResult(new ReadinessTestResponse(
            IdHelper.ToExternalId(Guid.NewGuid(), "test"),
            "Software Development Engineer",
            new List<TestQuestionDto>
            {
                new("q_001", "What is the difference between unit and integration testing?", "mcq",
                    new List<string> { "A: Unit tests one component", "B: Integration tests modules together", "C: Both are same", "D: None" })
            },
            20, 30));

    public Task<NcatStartResponse> StartNcatAsync(Guid userId, string attemptType) =>
        Task.FromResult(new NcatStartResponse(
            IdHelper.ToExternalId(Guid.NewGuid(), "ncat"),
            new List<NcatSectionDto>
            {
                new("Quantitative Aptitude", 20, 20),
                new("Verbal Ability", 20, 20),
                new("Logical Reasoning", 20, 20)
            }, 60));

    public Task<NcatSubmitResponse> SubmitNcatAsync(Guid userId, NcatSubmitRequest req) =>
        Task.FromResult(new NcatSubmitResponse(
            req.TestId, 78,
            new Dictionary<string, int> { ["quantitative"] = 28, ["verbal"] = 25, ["logical"] = 25 },
            new List<string> { "Quantitative Aptitude" },
            new List<string> { "Verbal Ability" }, 82.5m));

    public async Task<ExpertSpeakResponse> GetExpertSpeakAsync(int page, int limit)
    {
        var webinars = await _db.Webinars.OrderByDescending(w => w.Date)
            .Skip((page - 1) * limit).Take(limit).ToListAsync();
        return new ExpertSpeakResponse(webinars.Select(w => new WebinarDto(
            IdHelper.ToExternalId(w.Id, "ws"), w.Title, JsonHelper.DeserializeList(w.TagsJson),
            new WebinarSpeakerDto(w.SpeakerName, w.SpeakerRole),
            w.Date.ToString("yyyy-MM-dd"), w.Day, w.Time, w.RecordingUrl, w.Status)).ToList());
    }

    public async Task<InterviewQaListResponse> GetInterviewQaAsync(int page, int limit)
    {
        var questions = await _db.InterviewQuestions.OrderByDescending(q => q.Views)
            .Skip((page - 1) * limit).Take(limit).ToListAsync();
        return new InterviewQaListResponse(questions.Select(q => new InterviewQaListItemDto(
            IdHelper.ToExternalId(q.Id, "iq"), q.Question, q.ReadTimeMins, q.Views)).ToList());
    }

    public async Task<InterviewQaDetailDto> GetInterviewQaDetailAsync(Guid userId, Guid questionId)
    {
        var q = await _db.InterviewQuestions.FindAsync(questionId) ?? throw new KeyNotFoundException();
        return new InterviewQaDetailDto(
            IdHelper.ToExternalId(q.Id, "iq"), q.Question,
            "As an MCA student specializing in AI/ML, I bring strong analytical skills...",
            JsonHelper.DeserializeList(q.GenericAnswersJson ?? "[]"),
            JsonHelper.DeserializeList(q.TipsJson ?? "[]"),
            q.Views);
    }

    public async Task<CareerGuidanceResponse> GetCareerGuidanceAsync(string? category, int page, int limit)
    {
        var query = _db.CareerArticles.AsQueryable();
        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = category switch
            {
                "career_management" => CareerGuidanceCategory.CareerManagement,
                "hr_interview" => CareerGuidanceCategory.HrInterview,
                "interview_experiences" => CareerGuidanceCategory.InterviewExperiences,
                "learn" => CareerGuidanceCategory.Learn,
                _ => CareerGuidanceCategory.CareerManagement
            };
            query = query.Where(a => a.Category == cat);
        }

        var articles = await query.OrderByDescending(a => a.PublishedAt)
            .Skip((page - 1) * limit).Take(limit).ToListAsync();
        return new CareerGuidanceResponse(articles.Select(a => new CareerArticleDto(
            IdHelper.ToExternalId(a.Id, "cg"), a.Title, a.ReadTimeMins, a.Views, a.Likes,
            a.Type, a.ThumbnailUrl, JsonHelper.DeserializeList(a.TagsJson),
            a.PublishedAt.ToString("yyyy-MM-dd"))).ToList());
    }
}
