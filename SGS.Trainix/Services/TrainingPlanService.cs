using Microsoft.EntityFrameworkCore;
using SGS.Trainix.DataContext;
using SGS.Trainix.DTO;
using SGS.Trainix.Model;
using SGS.Trainix.Services.Contract;
using System.Text.Json;

namespace SGS.Trainix.Services
{
    public class TrainingPlanService : ITrainingPlanService
    {
        private readonly AppDbContext _db;

        public TrainingPlanService(AppDbContext db) => _db = db;

        public async Task<List<TrainingPlanResponse>> GetPlanByTrackAsync(string track)
        {
            var plans = await _db.TrainingPlans
                .Where(t => t.Track == track)
                .OrderBy(t => t.DayNumber)
                .ToListAsync();

            return plans.Select(MapToResponse).ToList();
        }

        public async Task<TrainingPlanResponse?> GetDayPlanAsync(string track, int day)
        {
            var plan = await _db.TrainingPlans
                .FirstOrDefaultAsync(t => t.Track == track && t.DayNumber == day);

            return plan == null ? null : MapToResponse(plan);
        }

        public async Task<TrainingPlanResponse> CreatePlanAsync(TrainingPlanRequest request)
        {
            var plan = MapToEntity(request);
            _db.TrainingPlans.Add(plan);
            await _db.SaveChangesAsync();
            return MapToResponse(plan);
        }

        public async Task<List<TrainingPlanResponse>> BulkCreatePlanAsync(List<TrainingPlanRequest> plans)
        {
            var entities = plans.Select(MapToEntity).ToList();
            _db.TrainingPlans.AddRange(entities);
            await _db.SaveChangesAsync();
            return entities.Select(MapToResponse).ToList();
        }

        public async Task<TrainingPlanResponse> UpdatePlanAsync(Guid id, TrainingPlanRequest request)
        {
            var plan = await _db.TrainingPlans.FindAsync(id)
                ?? throw new KeyNotFoundException("Training plan not found.");

            plan.Track = request.Track;
            plan.DayNumber = request.DayNumber;
            plan.Topic = request.Topic;
            plan.Subtopics = JsonSerializer.Serialize(request.Subtopics);
            plan.Content = request.Content;
            plan.Resources = JsonSerializer.Serialize(request.Resources);

            await _db.SaveChangesAsync();
            return MapToResponse(plan);
        }

        public async Task DeletePlanAsync(Guid id)
        {
            var plan = await _db.TrainingPlans.FindAsync(id)
                ?? throw new KeyNotFoundException("Training plan not found.");

            _db.TrainingPlans.Remove(plan);
            await _db.SaveChangesAsync();
        }

        // ── Helpers ──────────────────────────────────────────────────────────
        private static TrainingPlan MapToEntity(TrainingPlanRequest r) => new()
        {
            Track = r.Track,
            DayNumber = r.DayNumber,
            Topic = r.Topic,
            Subtopics = JsonSerializer.Serialize(r.Subtopics),
            Content = r.Content,
            Resources = JsonSerializer.Serialize(r.Resources)
        };

        private static TrainingPlanResponse MapToResponse(TrainingPlan p) => new()
        {
            Id = p.Id,
            Track = p.Track,
            DayNumber = p.DayNumber,
            Topic = p.Topic,
            Subtopics = JsonSerializer.Deserialize<List<string>>(p.Subtopics) ?? new(),
            Content = p.Content,
            Resources = JsonSerializer.Deserialize<List<string>>(p.Resources) ?? new()
        };
    }
}
