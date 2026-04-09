using System.ComponentModel.DataAnnotations;

namespace SGS.Trainix.Model
{
    public class TrainingPlan
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(50)]
        public string Track { get; set; } = string.Empty; // ".NET", "PHP", "Java"

        [Required]
        public int DayNumber { get; set; }

        [Required, MaxLength(255)]
        public string Topic { get; set; } = string.Empty;

        // Stored as JSON array string: ["Intro to C#","Variables","Loops"]
        public string Subtopics { get; set; } = "[]";

        // Markdown/HTML learning content shown to fresher
        public string Content { get; set; } = string.Empty;

        // Optional reference links stored as JSON array
        public string Resources { get; set; } = "[]";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<DayProgress> DayProgresses { get; set; } = new List<DayProgress>();
        public ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
    }
}
