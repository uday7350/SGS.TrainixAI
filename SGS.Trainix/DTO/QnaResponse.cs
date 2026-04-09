namespace SGS.Trainix.DTO
{
    public class QnaResponse
    {
        public string Answer { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty; // "PDF" | "AI"
        public double Confidence { get; set; }
    }
}
