//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using SGS.Trainix.DTO;
//using SGS.Trainix.Services.Contract;
//using System.Security.Claims;

//namespace SGS.Trainix.Controllers
//{
//    // ════════════════════════════════════════════════════════════════════
//    // QUIZ CONTROLLER
//    // GET  /api/quiz/{track}/{day}   – fetch questions (no answers)
//    // POST /api/quiz/submit          – submit answers, get result + unlock
//    // ════════════════════════════════════════════════════════════════════
//    [ApiController]
//    [Route("api/quiz")]
//    [Authorize(Roles = "Fresher")]
//    public class QuizController : ControllerBase
//    {
//        private readonly IQuizService _quiz;
//        public QuizController(IQuizService quiz) => _quiz = quiz;

//        /// <summary>Fetch quiz questions for a specific day (answers hidden)</summary>
//        [HttpGet("{track}/{day:int}")]
//        public async Task<IActionResult> GetQuiz(string track, int day)
//        {
//            try
//            {
//                var questions = await _quiz.GetQuizForDayAsync(track, day);
//                return Ok(questions);
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { message = ex.Message });
//            }
//        }

//        /// <summary>Submit quiz answers – grades, records attempt, unlocks next day if passed</summary>
//        [HttpPost("submit")]
//        public async Task<IActionResult> Submit([FromBody] SubmitQuizRequest req)
//        {
//            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
//            var result = await _quiz.SubmitQuizAsync(userId, req);
//            return Ok(result);
//        }
//    }
//}
