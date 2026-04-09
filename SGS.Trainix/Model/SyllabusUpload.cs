using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGS.Trainix.Model
{
    public class SyllabusUpload
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(50)]
        public string Track { get; set; } = string.Empty;

        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public int TotalDays { get; set; } // e.g. 60

        // "Pending" | "Processing" | "Completed" | "Failed"
        public string Status { get; set; } = "Pending";

        public string? ErrorMessage { get; set; }

        public Guid UploadedBy { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ProcessedAt { get; set; }
    }

    // Tracks vector-embedded PDF chunks stored in Pinecone/Qdrant
    public class VectorDocument
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid SyllabusUploadId { get; set; }

        [Required, MaxLength(50)]
        public string Track { get; set; } = string.Empty;

        // The unique ID used in the vector store (Pinecone/Qdrant)
        [Required, MaxLength(255)]
        public string VectorId { get; set; } = string.Empty;

        // The actual text chunk that was embedded
        public string ChunkText { get; set; } = string.Empty;

        public int ChunkIndex { get; set; }

        [MaxLength(255)]
        public string Topic { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(SyllabusUploadId))]
        public SyllabusUpload SyllabusUpload { get; set; } = null!;
    }
}
