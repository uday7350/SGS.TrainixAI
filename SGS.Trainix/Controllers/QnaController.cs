//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using SGS.Trainix.DTO;
//using SGS.Trainix.Services.Contract;

//namespace SGS.Trainix.Controllers
//{
//    // ════════════════════════════════════════════════════════════════════
//    // Q&A CONTROLLER   POST /api/qna/ask
//    // ════════════════════════════════════════════════════════════════════
//    [ApiController]
//    [Route("api/qna")]
//    [Authorize(Roles = "Fresher")]
//    public class QnaController : ControllerBase
//    {
//        private readonly IQnaService _qna;
//        public QnaController(IQnaService qna) => _qna = qna;

//        /// <summary>Ask a question – searches PDF vectors first, falls back to AI</summary>
//        [HttpPost("ask")]
//        public async Task<IActionResult> Ask([FromBody] QnaRequest req)
//        {
//            var result = await _qna.AskQuestionAsync(req);
//            return Ok(result);
//        }
//    }
//}
