//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using SGS.Trainix.DTO;
//using SGS.Trainix.Services.Contract;

//namespace SGS.Trainix.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AuthController : ControllerBase
//    {
//        private readonly IAuthService _auth;
//        public AuthController(IAuthService auth) => _auth = auth;

//        /// <summary>Register a new fresher</summary>
//        [HttpPost("register")]
//        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
//        {
//            try
//            {
//                var result = await _auth.RegisterAsync(req);
//                return Ok(result);
//            }
//            catch (InvalidOperationException ex)
//            {
//                return Conflict(new { message = ex.Message });
//            }
//        }

//        /// <summary>Login and get JWT token</summary>
//        [HttpPost("login")]
//        public async Task<IActionResult> Login([FromBody] LoginRequest req)
//        {
//            try
//            {
//                var result = await _auth.LoginAsync(req);
//                return Ok(result);
//            }
//            catch (UnauthorizedAccessException ex)
//            {
//                return Unauthorized(new { message = ex.Message });
//            }
//        }
//    }
//}
