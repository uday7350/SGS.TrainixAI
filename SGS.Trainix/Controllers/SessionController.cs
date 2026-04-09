//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using SGS.Trainix.Services.Contract;
//using System.Security.Claims;

//namespace SGS.Trainix.Controllers
//{
//    // ════════════════════════════════════════════════════════════════════
//    // DAILY SESSION CONTROLLER   GET /api/session/today
//    // ════════════════════════════════════════════════════════════════════
//    [ApiController]
//    [Route("api/session")]
//    [Authorize(Roles = "Fresher")]
//    public class SessionController : ControllerBase
//    {
//        private readonly IDailySessionService _session;
//        public SessionController(IDailySessionService session) => _session = session;

//        /// <summary>Get today's training content for the logged-in fresher</summary>
//        [HttpGet("today")]
//        public async Task<IActionResult> GetToday()
//        {
//            try
//            {
//                var userId = GetUserId();
//                var result = await _session.GetTodaySessionAsync(userId);
//                return Ok(result);
//            }
//            catch (InvalidOperationException ex)
//            {
//                return Forbid(ex.Message);
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { message = ex.Message });
//            }
//        }

//        /// <summary>Get full 60-day progress map for the fresher</summary>
//        [HttpGet("progress")]
//        public async Task<IActionResult> GetProgress()
//        {
//            var userId = GetUserId();
//            var result = await _session.GetFullProgressAsync(userId);
//            return Ok(result);
//        }

//        private Guid GetUserId() =>
//            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
//    }
//}
