using Microsoft.EntityFrameworkCore;
using SGS.Trainix.Model;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SGS.Trainix.DataContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<TrainingPlan> TrainingPlans => Set<TrainingPlan>();
        public DbSet<DayProgress> DayProgresses => Set<DayProgress>();
        public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
        public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
        public DbSet<QuizAnswer> QuizAnswers => Set<QuizAnswer>();
        public DbSet<SyllabusUpload> SyllabusUploads => Set<SyllabusUpload>();
        public DbSet<VectorDocument> VectorDocuments => Set<VectorDocument>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User – unique email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // TrainingPlan – unique per track + day
            modelBuilder.Entity<TrainingPlan>()
                .HasIndex(t => new { t.Track, t.DayNumber })
                .IsUnique();

            // DayProgress – unique per user + day
            modelBuilder.Entity<DayProgress>()
                .HasIndex(d => new { d.UserId, d.DayNumber })
                .IsUnique();

            // QuizAttempt – cascade delete with User
            modelBuilder.Entity<QuizAttempt>()
                .HasOne(q => q.User)
                .WithMany(u => u.QuizAttempts)
                .HasForeignKey(q => q.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // QuizAnswer – cascade delete with QuizAttempt
            modelBuilder.Entity<QuizAnswer>()
                .HasOne(a => a.QuizAttempt)
                .WithMany(q => q.QuizAnswers)
                .HasForeignKey(a => a.QuizAttemptId)
                .OnDelete(DeleteBehavior.Cascade);

            // VectorDocument – restrict delete (keep vectors even if upload record soft-deleted)
            modelBuilder.Entity<VectorDocument>()
                .HasOne(v => v.SyllabusUpload)
                .WithMany()
                .HasForeignKey(v => v.SyllabusUploadId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed: default Admin user (password: Admin@123 — hashed externally)
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Name = "Super Admin",
                Email = "admin@company.com",
                PasswordHash = "AQAAAAIAAYagAAAAEPlaceholderHashHere==",
                Track = "Admin",
                Role = "Admin",
                CurrentDay = 0,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        }
    }
}
