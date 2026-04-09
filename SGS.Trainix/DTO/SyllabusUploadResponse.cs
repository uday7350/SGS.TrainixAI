namespace SGS.Trainix.DTO
{
    // ─── Syllabus Upload ──────────────────────────────────────────────────────
    public class SyllabusUploadResponse
    {
        public Guid UploadId { get; set; }
        public string Track { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
