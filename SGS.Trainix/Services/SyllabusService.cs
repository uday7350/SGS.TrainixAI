using Microsoft.EntityFrameworkCore;
using SGS.Trainix.DataContext;
using SGS.Trainix.DTO;
using SGS.Trainix.Model;
using SGS.Trainix.Services.Contract;
using System.Text.Json;

namespace SGS.Trainix.Services
{
    public class SyllabusService : ISyllabusService
    {
        private readonly AppDbContext _db;
        private readonly IOpenAiService _openAi;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<SyllabusService> _logger;

        public SyllabusService(
            AppDbContext db,
            IOpenAiService openAi,
            IWebHostEnvironment env,
            ILogger<SyllabusService> logger)
        {
            _db = db;
            _openAi = openAi;
            _env = env;
            _logger = logger;
        }

        public async Task<SyllabusUploadResponse> UploadAndProcessAsync(
            IFormFile file, string track, int totalDays, Guid adminId)
        {
            // 1. Save the PDF file
            var uploadDir = Path.Combine(_env.ContentRootPath, "Uploads");
            Directory.CreateDirectory(uploadDir);
            var fileName = $"{track}_{DateTime.UtcNow:yyyyMMddHHmmss}_{file.FileName}";
            var filePath = Path.Combine(uploadDir, fileName);

            using (var stream = File.Create(filePath))
                await file.CopyToAsync(stream);

            // 2. Create upload record
            var upload = new SyllabusUpload
            {
                Track = track,
                FileName = fileName,
                FilePath = filePath,
                TotalDays = totalDays,
                Status = "Processing",
                UploadedBy = adminId
            };
            //_db.SyllabusUploads.Add(upload);
            //await _db.SaveChangesAsync();

            // 3. Extract text from PDF (use PdfPig or iTextSharp in real impl)
            var syllabusText = await ExtractTextFromPdfAsync(filePath);

            try
            {
                // 4. Ask AI to generate the N-day plan
                var planJson = await _openAi.Generate60DayPlanAsync(track, syllabusText, totalDays);

                // 5. Parse and save plans
                var planItems = JsonSerializer.Deserialize<List<AiPlanItem>>(
                    planJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (planItems != null)
                {
                    var existing = await _db.TrainingPlans
                        .Where(t => t.Track == track)
                        .ToListAsync();
                    _db.TrainingPlans.RemoveRange(existing); // replace old plan

                    var newPlans = planItems.Select(p => new TrainingPlan
                    {
                        Track = track,
                        DayNumber = p.DayNumber,
                        Topic = p.Topic,
                        Subtopics = JsonSerializer.Serialize(p.Subtopics),
                        Content = string.Empty, // content filled on demand via RAG
                        Resources = "[]"
                    }).ToList();

                    _db.TrainingPlans.AddRange(newPlans);
                }

                upload.Status = "Completed";
                upload.ProcessedAt = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process syllabus for track {Track}", track);
                upload.Status = "Failed";
                upload.ErrorMessage = ex.Message;
            }

            await _db.SaveChangesAsync();

            return new SyllabusUploadResponse
            {
                UploadId = upload.Id,
                Track = track,
                Status = upload.Status,
                Message = upload.Status == "Completed"
                    ? $"Successfully created {totalDays}-day plan for {track}."
                    : $"Processing failed: {upload.ErrorMessage}"
            };
        }

        private static Task<string> ExtractTextFromPdfAsync(string filePath)
        {
            // Wire up PdfPig: UglyToad.PdfPig NuGet
            // using var document = PdfDocument.Open(filePath);
            // var text = string.Join("\n", document.GetPages().Select(p => p.Text));
            // return Task.FromResult(text);

            // Placeholder:
            return Task.FromResult($"[Extracted PDF text from {Path.GetFileName(filePath)}]");
        }
    }
}
