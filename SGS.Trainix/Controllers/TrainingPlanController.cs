//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using SGS.Trainix.DTO;
//using SGS.Trainix.Services.Contract;

//namespace SGS.Trainix.Controllers
//{
//    // ════════════════════════════════════════════════════════════════════
//    // TRAINING PLAN CONTROLLER (Admin)
//    // GET    /api/plans/{track}
//    // GET    /api/plans/{track}/{day}
//    // POST   /api/plans
//    // POST   /api/plans/bulk
//    // PUT    /api/plans/{id}
//    // DELETE /api/plans/{id}
//    // ════════════════════════════════════════════════════════════════════
//    [ApiController]
//    [Route("api/plans")]
//    public class TrainingPlanController : ControllerBase
//    {
//        private readonly ITrainingPlanService _plans;
//        public TrainingPlanController(ITrainingPlanService plans) => _plans = plans;

//        [HttpGet("{track}")]
//        [Authorize]
//        public async Task<IActionResult> GetByTrack(string track)
//        {
//            var result = await _plans.GetPlanByTrackAsync(track);
//            return Ok(result);
//        }

//        [HttpGet("{track}/{day:int}")]
//        [Authorize]
//        public async Task<IActionResult> GetDay(string track, int day)
//        {
//            var result = await _plans.GetDayPlanAsync(track, day);
//            return result == null
//                ? NotFound(new { message = $"No plan for {track} Day {day}." })
//                : Ok(result);
//        }

//        [HttpPost]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Create([FromBody] TrainingPlanRequest req)
//        {
//            var result = await _plans.CreatePlanAsync(req);
//            return CreatedAtAction(nameof(GetDay),
//                new { track = result.Track, day = result.DayNumber }, result);
//        }

//        [HttpPost("bulk")]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> BulkCreate([FromBody] List<TrainingPlanRequest> plans)
//        {
//            var result = await _plans.BulkCreatePlanAsync(plans);
//            return Ok(result);
//        }

//        [HttpPut("{id:guid}")]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Update(Guid id, [FromBody] TrainingPlanRequest req)
//        {
//            try
//            {
//                var result = await _plans.UpdatePlanAsync(id, req);
//                return Ok(result);
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { message = ex.Message });
//            }
//        }

//        [HttpDelete("{id:guid}")]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> Delete(Guid id)
//        {
//            try
//            {
//                await _plans.DeletePlanAsync(id);
//                return NoContent();
//            }
//            catch (KeyNotFoundException ex)
//            {
//                return NotFound(new { message = ex.Message });
//            }
//        }
//    }
//}
