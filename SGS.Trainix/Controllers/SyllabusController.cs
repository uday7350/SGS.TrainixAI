using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SGS.Trainix.Services.Contract;
using System.Security.Claims;

namespace SGS.Trainix.Controllers
{
    // ════════════════════════════════════════════════════════════════════
    // SYLLABUS CONTROLLER (Admin)   POST /api/syllabus/upload
    // ════════════════════════════════════════════════════════════════════
    [ApiController]
    [Route("api/syllabus")]
    //[Authorize(Roles = "Admin")]
    public class SyllabusController : ControllerBase
    {
        private readonly ISyllabusService _syllabus;
        public SyllabusController(ISyllabusService syllabus) => _syllabus = syllabus;

        /// <summary>Upload PDF syllabus – AI generates the N-day plan automatically</summary>
        [HttpPost("upload")]
        [RequestSizeLimit(20_000_000)] // 20 MB
        public async Task<IActionResult> Upload(
            IFormFile file,
            [FromQuery] string track,
            [FromQuery] int totalDays = 60)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No file uploaded." });

            if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Only PDF files are accepted." });

            //var adminId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _syllabus.UploadAndProcessAsync(file, track, totalDays, new Guid());
            return Ok(result);
        }
    }
}
