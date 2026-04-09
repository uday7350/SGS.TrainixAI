using SGS.Trainix.Model;
using SGS.Trainix.Services.Contract;

namespace SGS.Trainix.Services
{
    public class OpenAiService : IOpenAiService
    {
        private readonly HttpClient _http;
        private readonly string _model = "gpt-4o";

        public OpenAiService(IHttpClientFactory factory) =>
            _http = factory.CreateClient("OpenAI");

        public async Task<string> GenerateAnswerAsync(string question, string track, string dayTopic)
        {
            var prompt = $"""
                You are a technical trainer specializing in {track} development.
                The fresher is currently studying: {dayTopic}.
                Answer the following question clearly with examples:
 
                Question: {question}
                """;

            return await CallChatAsync(prompt);
        }

        public async Task<string> GenerateAnswerWithContextAsync(string question, string context)
        {
            var prompt = $"""
                You are a technical trainer. Use ONLY the context below to answer the question.
                If the answer is not in the context, say "I couldn't find this in the training material."
 
                Context:
                {context}
 
                Question: {question}
                """;

            return await CallChatAsync(prompt);
        }

        public async Task<string> Generate60DayPlanAsync(string track, string syllabusText, int totalDays)
        {
            var prompt = $"""
                You are a senior technical trainer for {track} development.
                Based on this syllabus, create a structured {totalDays}-day training plan.
                Return a JSON array where each item has: dayNumber, topic, subtopics (array), estimatedHours.
 
                Syllabus:
                {syllabusText}
 
                Return ONLY valid JSON, no explanation.
                """;

            return await CallChatAsync(prompt);
        }

        public async Task<List<string>> GenerateQuizQuestionsAsync(string topic, string content)
        {
            var prompt = $"""
                Generate 10 multiple-choice quiz questions for the topic: {topic}.
                Use this learning content as reference:
                {content}
 
                Return a JSON array of objects with: questionText, options (array of 4), correctAnswer, explanation.
                Return ONLY valid JSON.
                """;

            var json = await CallChatAsync(prompt);
            return new List<string> { json }; // parse downstream
        }

        private async Task<string> CallChatAsync(string prompt)
        {
            var payload = new
            {
                model = _model,
                messages = new[] { new { role = "user", content = prompt } },
                max_tokens = 1500
            };

            var response = await _http.PostAsJsonAsync("chat/completions", payload);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OpenAiChatResponse>();
            return result?.Choices?[0]?.Message?.Content ?? string.Empty;
        }
    }
}
