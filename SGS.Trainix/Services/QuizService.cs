using Microsoft.EntityFrameworkCore;
using SGS.Trainix.DataContext;
using SGS.Trainix.DTO;
using SGS.Trainix.Model;
using SGS.Trainix.Services.Contract;
using System.Text.Json;

namespace SGS.Trainix.Services
{
    public class QuizService : IQuizService
    {
        private readonly AppDbContext _db;
        private const decimal PassMark = 70m; // 70% to pass

        public QuizService(AppDbContext db) => _db = db;

        public async Task<List<QuizQuestionDto>> GetQuizForDayAsync(string track, int day)
        {
            var plan = await _db.TrainingPlans
                .Include(t => t.QuizQuestions)
                .FirstOrDefaultAsync(t => t.Track == track && t.DayNumber == day)
                ?? throw new KeyNotFoundException($"No plan found for {track} Day {day}.");

            // Return up to 10 questions, shuffled
            return plan.QuizQuestions
                .OrderBy(_ => Guid.NewGuid())
                .Take(10)
                .Select(q => new QuizQuestionDto
                {
                    QuestionId = q.Id,
                    QuestionText = q.QuestionText,
                    Options = JsonSerializer.Deserialize<List<string>>(q.Options) ?? new()
                })
                .ToList();
        }

        public async Task<QuizResultResponse> SubmitQuizAsync(Guid userId, SubmitQuizRequest request)
        {
            var user = await _db.Users.FindAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");

            var questionIds = request.Answers.Select(a => a.QuestionId).ToList();
            var questions = await _db.QuizQuestions
                .Where(q => questionIds.Contains(q.Id))
                .ToListAsync();

            // Grade answers
            var reviewItems = new List<QuizReviewItem>();
            int correct = 0;

            foreach (var answer in request.Answers)
            {
                var question = questions.FirstOrDefault(q => q.Id == answer.QuestionId);
                if (question == null) continue;

                bool isCorrect = string.Equals(
                    answer.SelectedAnswer.Trim(),
                    question.CorrectAnswer.Trim(),
                    StringComparison.OrdinalIgnoreCase);

                if (isCorrect) correct++;

                reviewItems.Add(new QuizReviewItem
                {
                    QuestionText = question.QuestionText,
                    YourAnswer = answer.SelectedAnswer,
                    CorrectAnswer = question.CorrectAnswer,
                    IsCorrect = isCorrect,
                    Explanation = question.Explanation
                });
            }

            int total = request.Answers.Count;
            decimal score = total == 0 ? 0 : Math.Round((decimal)correct / total * 100, 2);
            bool passed = score >= PassMark;

            // Find previous attempt count
            int attemptNumber = await _db.QuizAttempts
                .CountAsync(q => q.UserId == userId && q.DayNumber == request.DayNumber) + 1;

            // Save attempt
            var attempt = new QuizAttempt
            {
                UserId = userId,
                TrainingPlanId = request.TrainingPlanId,
                DayNumber = request.DayNumber,
                TotalQuestions = total,
                CorrectAnswers = correct,
                Score = score,
                Passed = passed,
                AttemptNumber = attemptNumber,
                QuizAnswers = request.Answers.Select(a =>
                {
                    var q = questions.FirstOrDefault(x => x.Id == a.QuestionId);
                    return new QuizAnswer
                    {
                        QuizQuestionId = a.QuestionId,
                        SelectedAnswer = a.SelectedAnswer,
                        IsCorrect = q != null && string.Equals(
                            a.SelectedAnswer.Trim(), q.CorrectAnswer.Trim(),
                            StringComparison.OrdinalIgnoreCase)
                    };
                }).ToList()
            };

            _db.QuizAttempts.Add(attempt);

            bool nextDayUnlocked = false;

            if (passed)
            {
                // Mark today as completed
                var todayProgress = await _db.DayProgresses
                    .FirstOrDefaultAsync(d => d.UserId == userId && d.DayNumber == request.DayNumber);

                if (todayProgress != null)
                {
                    todayProgress.IsCompleted = true;
                    todayProgress.CompletedAt = DateTime.UtcNow;
                }

                // Unlock next day
                int nextDay = request.DayNumber + 1;
                var nextPlan = await _db.TrainingPlans
                    .FirstOrDefaultAsync(t => t.Track == user.Track && t.DayNumber == nextDay);

                if (nextPlan != null)
                {
                    bool alreadyUnlocked = await _db.DayProgresses
                        .AnyAsync(d => d.UserId == userId && d.DayNumber == nextDay);

                    if (!alreadyUnlocked)
                    {
                        _db.DayProgresses.Add(new DayProgress
                        {
                            UserId = userId,
                            TrainingPlanId = nextPlan.Id,
                            DayNumber = nextDay,
                            IsUnlocked = true
                        });
                        nextDayUnlocked = true;
                    }

                    // Advance user's current day
                    if (user.CurrentDay == request.DayNumber)
                        user.CurrentDay = nextDay;
                }
            }

            await _db.SaveChangesAsync();

            return new QuizResultResponse
            {
                TotalQuestions = total,
                CorrectAnswers = correct,
                Score = score,
                Passed = passed,
                Message = passed
                    ? $"Congratulations! You scored {score}% and unlocked Day {request.DayNumber + 1}."
                    : $"You scored {score}%. You need {PassMark}% to pass. Please review and try again.",
                NextDayUnlocked = nextDayUnlocked,
                Review = reviewItems
            };
        }
    }
}
