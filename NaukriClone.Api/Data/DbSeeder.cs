using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Enums;
using NaukriClone.Api.Models;

namespace NaukriClone.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        if (await db.Users.AnyAsync()) return;

        var admin = new User
        {
            Name = "System Admin",
            Email = "admin@naukriclone.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Mobile = "9000000000",
            Role = UserRole.Admin,
            WorkStatus = WorkStatus.Experienced
        };
        db.Users.Add(admin);

        var user = new User
        {
            Name = "Athul Das",
            Email = "athul@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Secret@123"),
            Mobile = "9876543210",
            WorkStatus = WorkStatus.Fresher,
            Bio = "MCA AI/ML student passionate about software development",
            SkillsJson = JsonSerializer.Serialize(new[] { "Angular", ".NET", "SQL" }),
            EducationJson = JsonSerializer.Serialize(new[]
            {
                new { degree = "MCA", field = "Artificial Intelligence and Machine Learning", institution = "LEAD College of Management", graduationYear = 2026 }
            })
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        db.UserProfiles.Add(new UserProfile
        {
            UserId = user.Id,
            CompletionPct = 86,
            SearchAppearances = 239,
            RecruiterActions = 29,
            ProfileViews = 14,
            ResumeDownloads = 3
        });

        var recruiter = new Recruiter
        {
            CompanyName = "TechCorp India Pvt Ltd",
            ContactName = "Ravi Kumar",
            Email = "ravi@techcorp.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Recruiter@123"),
            Mobile = "9123456789",
            Designation = "HR Manager",
            CompanySize = "501-1000",
            Industry = "IT Services & Consulting",
            Verified = true,
            Status = AccountStatus.Active
        };
        db.Recruiters.Add(recruiter);

        var company = new Company
        {
            Name = "Akamai",
            LogoUrl = "/uploads/companies/akamai.png",
            Rating = 4.4m,
            ReviewCount = 1200,
            Industry = "Technology"
        };
        db.Companies.Add(company);
        await db.SaveChangesAsync();

        db.Jobs.Add(new Job
        {
            Title = "Software Engineer",
            Description = "We are looking for a software engineer with strong fundamentals.",
            SkillsJson = JsonSerializer.Serialize(new[] { "JavaScript", "Node.js", "REST APIs" }),
            ExperienceMin = 0,
            ExperienceMax = 2,
            Location = "Bengaluru, New Delhi",
            SalaryMin = 600000,
            SalaryMax = 1200000,
            JobType = JobType.FullTime,
            WorkMode = WorkMode.Hybrid,
            ApplyType = ApplyType.EasyApply,
            RecruiterId = recruiter.Id,
            CompanyId = company.Id,
            Category = "Software & IT",
            TagsJson = JsonSerializer.Serialize(new[] { "remote", "fulltime" }),
            Status = JobStatus.Approved
        });

        db.Contests.AddRange(
            new Contest
            {
                Name = "Codequezt #31 - Coding Challenge",
                Type = ContestType.CodingContest,
                Organizer = "naukri campus",
                Description = "Put your coding skills to the test...",
                Rounds = 1,
                DurationMins = 120,
                Date = new DateTime(2026, 6, 14),
                EnrolledCount = 9029,
                RegistrationDeadline = new DateTime(2026, 6, 14, 18, 55, 0, DateTimeKind.Utc),
                Status = ContestStatus.Upcoming,
                PrizeFirst = 6000,
                Certificates = true,
                TagsJson = JsonSerializer.Serialize(new[] { "coding", "codequezt" })
            },
            new Contest
            {
                Name = "DataQuezt #1 - SQL and Data Analysis Basics",
                Type = ContestType.Quiz,
                Organizer = "naukri campus",
                Rounds = 1,
                DurationMins = 30,
                Date = new DateTime(2026, 6, 21),
                EnrolledCount = 12355,
                RegistrationDeadline = new DateTime(2026, 6, 21, 18, 55, 0, DateTimeKind.Utc),
                Status = ContestStatus.Upcoming
            }
        );

        db.CareerRoles.AddRange(
            new CareerRole
            {
                Title = "Audit & Control Trainee",
                IndustriesJson = JsonSerializer.Serialize(new[] { "All Industries" }),
                AvgSalaryLPA = 6,
                KeySkillsJson = JsonSerializer.Serialize(new[] { "Analytical", "Critical Thinking", "Accounting" }),
                HiringCompaniesJson = JsonSerializer.Serialize(new[] { new { name = "Deloitte", logoUrl = "/uploads/deloitte.png" } }),
                Popularity = "high",
                DegreesJson = JsonSerializer.Serialize(new[] { "BCA", "BBA" })
            },
            new CareerRole
            {
                Title = "Software Development Engineer",
                IndustriesJson = JsonSerializer.Serialize(new[] { "Software Product company" }),
                AvgSalaryLPA = 4,
                KeySkillsJson = JsonSerializer.Serialize(new[] { "Test Automation", "Manual Testing" }),
                HiringCompaniesJson = JsonSerializer.Serialize(new[] { new { name = "Sciative", logoUrl = "/uploads/sciative.png" } }),
                Popularity = "medium",
                DegreesJson = JsonSerializer.Serialize(new[] { "BCA", "B.Tech" })
            }
        );

        db.Webinars.Add(new Webinar
        {
            Title = "How to Build AI Products That Get You Hired for Your First Job!",
            TagsJson = JsonSerializer.Serialize(new[] { "AI Products", "Chatbots" }),
            SpeakerName = "Naivedya Jain",
            SpeakerRole = "Staff Product Manager, AI Platforms at Walmart",
            Date = new DateTime(2026, 3, 23),
            Day = "Monday",
            Time = "6:00 PM - 7:00 PM",
            Status = "completed"
        });

        db.InterviewQuestions.AddRange(
            new InterviewQuestion { Question = "Tell me about yourself?", Views = 6750 },
            new InterviewQuestion { Question = "Why should we hire you?", Views = 7600 }
        );

        db.CareerArticles.Add(new CareerArticle
        {
            Title = "How to Become a UI/UX Designer in India",
            Content = "Curious about how to become a UI/UX designer...",
            ReadTimeMins = 8,
            Views = 12270,
            Type = "explained",
            Category = CareerGuidanceCategory.CareerManagement,
            TagsJson = JsonSerializer.Serialize(new[] { "Career management" })
        });

        db.ResumeTemplates.AddRange(
            new ResumeTemplate { Name = "Varsha Gupta", Style = "modern", PreviewUrl = "/uploads/templates/tmpl_001.jpg", DownloadCount = 170000 },
            new ResumeTemplate { Name = "Amit Jain", Style = "minimal", PreviewUrl = "/uploads/templates/tmpl_002.jpg", DownloadCount = 170000 }
        );

        db.Notifications.AddRange(
            new Notification
            {
                UserId = user.Id,
                Type = NotificationType.RecruiterInvite,
                Message = "Recruiter has invited you for MEGA WALK-IN Interview at TMB Bank",
                Source = "Tamilnad Mercantile Bank Careers"
            },
            new Notification
            {
                UserId = user.Id,
                Type = NotificationType.JobRecommendation,
                Message = "9 new job recommendations based on your profile"
            }
        );

        await db.SaveChangesAsync();
    }
}
