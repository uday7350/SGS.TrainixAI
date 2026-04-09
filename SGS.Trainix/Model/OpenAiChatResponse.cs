namespace SGS.Trainix.Model
{
    // Minimal OpenAI response shape
    internal class OpenAiChatResponse
    {
        public List<OpenAiChoice>? Choices { get; set; }
    }
}
