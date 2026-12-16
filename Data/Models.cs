using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PsychoTest.Models
{
    public class Assessment
    {
        public int Id { get; set; }
        [MaxLength(40)] public string Key { get; set; } = "";
        public string Name { get; set; } = "";
        public string Language { get; set; } = "hi";
        public string Instructions { get; set; } = "";
        public string? Folder { get; set; }
        public bool IsArchived { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int MaxViolations { get; set; } = 3;
        public bool ShowResult { get; set; }
        public int BufferMin { get; set; }
    }
    public class Section
    {
        public int Id { get; set; } public int AssessmentId { get; set; } public int Order { get; set; }
        public string Name { get; set; } = ""; public int Minutes { get; set; } = 25;
        public string Kind { get; set; } = "pair";   // pair = left/right statements (5 options), mcq = 4 options
        public string Intro { get; set; } = "";
    }
    public class Question
    {
        public int Id { get; set; } public int SectionId { get; set; } public int Order { get; set; }
        public string Kind { get; set; } = "pair";
        public string Text { get; set; } = "";
        public string A { get; set; } = ""; public string B { get; set; } = ""; public string C { get; set; } = ""; public string D { get; set; } = "";
        public string Points { get; set; } = "";     // mcq: points per option, e.g. "4,2,0,1"
        public string Competency { get; set; } = "";
        public bool Reverse { get; set; }            // pair: true = left statement is the desirable one
    }
    public class Participant
    {
        public int Id { get; set; } public int AssessmentId { get; set; }
        public int Code { get; set; }
        [MaxLength(40)] public string Token { get; set; } = "";
        [MaxLength(200)] public string Email { get; set; } = "";
        public string FirstName { get; set; } = ""; public string LastName { get; set; } = "";
        public DateTime? Dob { get; set; } public string Phone { get; set; } = ""; public string Gender { get; set; } = ""; public string Country { get; set; } = "";
        public DateTime RegisteredAt { get; set; } = DateTime.Now; public DateTime? StartedAt { get; set; } public DateTime? FinishedAt { get; set; }
        public DateTime LastSeen { get; set; } = DateTime.Now;
        public string Status { get; set; } = "YetToStart";   // YetToStart, InProgress, Completed, Blocked, Stopped
        public string Detail { get; set; } = "";
        public int Violations { get; set; }
        public bool ResultShared { get; set; }
        public string Name => (FirstName + " " + LastName).Trim();
    }
    public class SectionRun { public int Id { get; set; } public int ParticipantId { get; set; } public int SectionId { get; set; } public DateTime StartedAt { get; set; } = DateTime.Now; public DateTime? FinishedAt { get; set; } }
    public class Reply { public int Id { get; set; } public int ParticipantId { get; set; } public int QuestionId { get; set; } public int Value { get; set; } }
    public class ProctorEvent { public int Id { get; set; } public int ParticipantId { get; set; } public string Type { get; set; } = ""; public DateTime At { get; set; } = DateTime.Now; }
    public class AppUser
    {
        public int Id { get; set; } public string Name { get; set; } = ""; [MaxLength(200)] public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = ""; public string Role { get; set; } = "Admin"; public bool IsActive { get; set; } = true;
        public string? OtpHash { get; set; } public DateTime? OtpExpiry { get; set; } public int OtpTries { get; set; }
    }
}

namespace PsychoTest.Data
{
    using PsychoTest.Models;
    public class AppDb : DbContext
    {
        public AppDb(DbContextOptions<AppDb> o) : base(o) { }
        public DbSet<Assessment> Assessments => Set<Assessment>();
        public DbSet<Section> Sections => Set<Section>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Participant> Participants => Set<Participant>();
        public DbSet<SectionRun> SectionRuns => Set<SectionRun>();
        public DbSet<Reply> Replies => Set<Reply>();
        public DbSet<ProctorEvent> ProctorEvents => Set<ProctorEvent>();
        public DbSet<AppUser> Users => Set<AppUser>();
        protected override void OnModelCreating(ModelBuilder m)
        {
            m.Entity<Assessment>().HasIndex(a => a.Key).IsUnique();
            m.Entity<Participant>().HasIndex(p => new { p.AssessmentId, p.Email }).IsUnique();
            m.Entity<Participant>().HasIndex(p => p.Token);
            m.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();
        }
    }
}
