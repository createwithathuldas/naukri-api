namespace NaukriClone.Api.DTOs;

public record ResumeTemplateDto(string Id, string Name, string Style, string PreviewUrl);
public record ResumeTemplatesResponse(List<ResumeTemplateDto> Templates, int TotalDownloads);

public record ResumeProfileDataDto(
    string Name,
    string Email,
    string Mobile,
    List<object>? Education,
    List<string>? Skills,
    List<object>? Experience,
    List<object>? Projects
);

public record GenerateResumeRequest(string TemplateId, ResumeProfileDataDto ProfileData);
public record GenerateResumeResponse(string ResumeId, string ResumeUrl, string Message);
