//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using SGS.Trainix.Services.Contract;

//namespace SGS.Trainix.Controllers
//{
//    // ════════════════════════════════════════════════════════════════════
//    // ADMIN CONTROLLER   GET /api/admin/dashboard
//    // ════════════════════════════════════════════════════════════════════
//    [ApiController]
//    [Route("api/admin")]
//    [Authorize(Roles = "Admin")]
//    public class AdminController : ControllerBase
//    {
//        private readonly IAdminService _admin;
//        public AdminController(IAdminService admin) => _admin = admin;

//        /// <summary>Overall dashboard – freshers, tracks, completion, scores</summary>
//        [HttpGet("dashboard")]
//        public async Task<IActionResult> Dashboard()
//        {
//            var result = await _admin.GetDashboardAsync();
//            return Ok(result);
//        }
//    }
//}
