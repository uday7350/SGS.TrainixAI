using Microsoft.EntityFrameworkCore;
using SGS.Trainix.DataContext;
using SGS.Trainix.DTO;
using SGS.Trainix.Services.Contract;
using System.Text.Json;

namespace SGS.Trainix.Services
{
    public class DailySessionService : IDailySessionService
    {
        private readonly AppDbContext _db;

        public DailySessionService(AppDbContext db) => _db = db;

        public async Task<DailySessionResponse> GetTodaySessionAsync(Guid userId)
        {
            var user = await _db.Users.FindAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");

            var dayProgress = await _db.DayProgresses
                .FirstOrDefaultAsync(d => d.UserId == userId && d.DayNumber == user.CurrentDay);

            if (dayProgress == null || !dayProgress.IsUnlocked)
                throw new InvalidOperationException(
                    $"Day {user.CurrentDay} is not unlocked yet. Complete the previous day's quiz.");

            var plan = await _db.TrainingPlans
                .FirstOrDefaultAsync(t => t.Track == user.Track && t.DayNumber == user.CurrentDay)
                ?? throw new KeyNotFoundException($"No training plan found for {user.Track} Day {user.CurrentDay}.");

            // Check if today's quiz was already passed
            var quizPassed = await _db.QuizAttempts
                .AnyAsync(q => q.UserId == userId && q.DayNumber == user.CurrentDay && q.Passed);

            var totalDays = await _db.TrainingPlans.CountAsync(t => t.Track == user.Track);

            return new DailySessionResponse
            {
                WelcomeMessage = $"Welcome back, {user.Name}! Here is your Day {user.CurrentDay} training.",
                DayNumber = user.CurrentDay,
                Topic = plan.Topic,
                Subtopics = JsonSerializer.Deserialize<List<string>>(plan.Subtopics) ?? new(),
                Content = plan.Content,
                Resources = JsonSerializer.Deserialize<List<string>>(plan.Resources) ?? new(),
                QuizPassed = quizPassed,
                IsLastDay = user.CurrentDay == totalDays
            };
        }

        public async Task<List<DayProgressResponse>> GetFullProgressAsync(Guid userId)
        {
            var user = await _db.Users.FindAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");

            var plans = await _db.TrainingPlans
                .Where(t => t.Track == user.Track)
                .OrderBy(t => t.DayNumber)
                .ToListAsync();

            var progresses = await _db.DayProgresses
                .Where(d => d.UserId == userId)
                .ToListAsync();

            var bestScores = await _db.QuizAttempts
                .Where(q => q.UserId == userId)
                .GroupBy(q => q.DayNumber)
                .Select(g => new { Day = g.Key, Best = g.Max(q => q.Score) })
                .ToDictionaryAsync(x => x.Day, x => x.Best);

            return plans.Select(plan =>
            {
                var prog = progresses.FirstOrDefault(p => p.DayNumber == plan.DayNumber);
                return new DayProgressResponse
                {
                    DayNumber = plan.DayNumber,
                    Topic = plan.Topic,
                    IsUnlocked = prog?.IsUnlocked ?? false,
                    IsCompleted = prog?.IsCompleted ?? false,
                    CompletedAt = prog?.CompletedAt,
                    BestScore = bestScores.TryGetValue(plan.DayNumber, out var s) ? s : null
                };
            }).ToList();
        }
    }
}