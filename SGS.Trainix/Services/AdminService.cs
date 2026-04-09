using Microsoft.EntityFrameworkCore;
using SGS.Trainix.DataContext;
using SGS.Trainix.DTO;
using SGS.Trainix.Services.Contract;

namespace SGS.Trainix.Services
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _db;

        public AdminService(AppDbContext db) => _db = db;

        public async Task<AdminDashboardResponse> GetDashboardAsync()
        {
            var freshers = await _db.Users
                .Where(u => u.Role == "Fresher" && u.IsActive)
                .ToListAsync();

            var today = DateTime.UtcNow.Date;
            var activeToday = await _db.QuizAttempts
                .Where(q => q.AttemptedAt >= today)
                .Select(q => q.UserId)
                .Distinct()
                .CountAsync();

            var trackCounts = freshers
                .GroupBy(u => u.Track)
                .ToDictionary(g => g.Key, g => g.Count());

            var planCounts = await _db.TrainingPlans
                .GroupBy(t => t.Track)
                .ToDictionaryAsync(g => g.Key, g => g.Count());

            var avgScores = await _db.QuizAttempts
                .GroupBy(q => q.UserId)
                .Select(g => new { UserId = g.Key, Avg = g.Average(q => (double)q.Score) })
                .ToDictionaryAsync(x => x.UserId, x => x.Avg);

            var summaries = freshers.Select(u =>
            {
                int totalDays = planCounts.TryGetValue(u.Track, out var t) ? t : 60;
                decimal pct = totalDays == 0 ? 0 : Math.Round((decimal)u.CurrentDay / totalDays * 100, 1);
                avgScores.TryGetValue(u.Id, out var avg);

                return new FresherProgressSummary
                {
                    UserId = u.Id,
                    Name = u.Name,
                    Track = u.Track,
                    CurrentDay = u.CurrentDay,
                    TotalDays = totalDays,
                    CompletionPercent = pct,
                    AverageScore = (decimal)Math.Round(avg, 1)
                };
            }).ToList();

            return new AdminDashboardResponse
            {
                TotalFreshers = freshers.Count,
                ActiveToday = activeToday,
                FreshersByTrack = trackCounts,
                Freshers = summaries
            };
        }
    }
}
