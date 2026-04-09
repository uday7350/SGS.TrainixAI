using SGS.Trainix.DataContext;
using SGS.Trainix.DTO;
using SGS.Trainix.Services.Contract;

namespace SGS.Trainix.Services
{
    public class QnaService : IQnaService
    {
        private readonly AppDbContext _db;
        private readonly IVectorSearchService _vectorSearch;
        private readonly IOpenAiService _openAi;
        private const double ConfidenceThreshold = 0.75;

        public QnaService(
            AppDbContext db,
            IVectorSearchService vectorSearch,
            IOpenAiService openAi)
        {
            _db = db;
            _vectorSearch = vectorSearch;
            _openAi = openAi;
        }

        public async Task<QnaResponse> AskQuestionAsync(QnaRequest request)
        {
            // Step 1: Search company PDF vectors
            var vectorResult = await _vectorSearch.SearchAsync(
                query: request.Question,
                track: request.Track,
                topK: 5);

            if (vectorResult.Confidence >= ConfidenceThreshold)
            {
                // Answer from company PDF context
                var answer = await _openAi.GenerateAnswerWithContextAsync(
                    question: request.Question,
                    context: vectorResult.Context);

                return new QnaResponse
                {
                    Answer = answer,
                    Source = "PDF",
                    Confidence = vectorResult.Confidence
                };
            }

            // Step 2: Fallback to OpenAI general knowledge
            var fallbackAnswer = await _openAi.GenerateAnswerAsync(
                question: request.Question,
                track: request.Track,
                dayTopic: request.DayNumber.ToString());

            return new QnaResponse
            {
                Answer = fallbackAnswer,
                Source = "AI",
                Confidence = 0.9 // OpenAI general answer, high confidence but external
            };
        }
    }
}
