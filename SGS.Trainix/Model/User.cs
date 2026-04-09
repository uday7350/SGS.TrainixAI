using System.ComponentModel.DataAnnotations;

namespace SGS.Trainix.Model
{
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Track { get; set; } = string.Empty; // e.g. ".NET", "PHP", "Java"

        public string Role { get; set; } = "Fresher"; // "Fresher" | "Admin"

        public int CurrentDay { get; set; } = 1;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<DayProgress> DayProgresses { get; set; } = new List<DayProgress>();
        public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
    }
}
