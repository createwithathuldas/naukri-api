using Microsoft.EntityFrameworkCore;
using NaukriClone.Api.Models;

namespace NaukriClone.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Recruiter> Recruiters => Set<Recruiter>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<SavedJob> SavedJobs => Set<SavedJob>();
    public DbSet<JobAlert> JobAlerts => Set<JobAlert>();
    public DbSet<JobInvite> JobInvites => Set<JobInvite>();
    public DbSet<Contest> Contests => Set<Contest>();
    public DbSet<ContestEnrollment> ContestEnrollments => Set<ContestEnrollment>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<RecruiterNotification> RecruiterNotifications => Set<RecruiterNotification>();
    public DbSet<CareerRole> CareerRoles => Set<CareerRole>();
    public DbSet<Webinar> Webinars => Set<Webinar>();
    public DbSet<InterviewQuestion> InterviewQuestions => Set<InterviewQuestion>();
    public DbSet<CareerArticle> CareerArticles => Set<CareerArticle>();
    public DbSet<ResumeTemplate> ResumeTemplates => Set<ResumeTemplate>();
    public DbSet<GeneratedResume> GeneratedResumes => Set<GeneratedResume>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<OtpVerification> OtpVerifications => Set<OtpVerification>();
    public DbSet<ApplicantMessage> ApplicantMessages => Set<ApplicantMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.Mobile);
            e.HasOne(u => u.Profile).WithOne(p => p.User).HasForeignKey<UserProfile>(p => p.UserId);
        });

        modelBuilder.Entity<Recruiter>(e => e.HasIndex(r => r.Email).IsUnique());

        modelBuilder.Entity<SavedJob>(e =>
        {
            e.HasIndex(s => new { s.UserId, s.JobId }).IsUnique();
        });

        modelBuilder.Entity<ContestEnrollment>(e =>
        {
            e.HasIndex(c => new { c.UserId, c.ContestId }).IsUnique();
        });

        modelBuilder.Entity<JobApplication>(e =>
        {
            e.HasIndex(a => new { a.UserId, a.JobId }).IsUnique();
        });
    }
}
