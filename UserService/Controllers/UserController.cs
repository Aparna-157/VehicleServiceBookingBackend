//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using UserService.Data;
//using UserService.Models;

//namespace UserService.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UserController : ControllerBase
//    {
//        private readonly UserDbContext _context;

//        public UserController(UserDbContext context)
//        {
//            _context = context;
//        }

//        [HttpPost("register")]
//        [AllowAnonymous]
//        public IActionResult Register([FromBody] User user)
//        {
//            if (_context.Users.Any(u => u.Email == user.Email))
//            {
//                return BadRequest(new { message = "Email already exists. Please use a different email." });
//            }
//            user.Role = "User"; // ✅ Default role
//            user.RegistrationDate = DateTime.Now;
//            _context.Users.Add(user);
//            _context.SaveChanges();
//            return Ok(new { message = "User registered successfully" });
//        }
//        //[HttpPost("validate")]
//        //public IActionResult ValidateUser([FromBody] Login login)
//        //{
//        //    var user = _context.Users.FirstOrDefault(u => u.Email == login.Email && u.PasswordHash == login.Password);
//        //    if (user == null) return Unauthorized("Invalid credentials");
//        //    return Ok(new { user.Email, user.Role });
//        //}


//        [HttpGet("{id}")]
//        [Authorize]
//        public IActionResult GetUserById(int id)
//        {
//            var user = _context.Users.Find(id);
//            if (user == null) return NotFound();
//            return Ok(user);
//        }
//        [HttpGet("me")]
//        [Authorize]
//        public IActionResult GetCurrentUser()
//        {
//            var userIdClaim = User.FindFirst("UserId")?.Value;
//            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

//            if (!int.TryParse(userIdClaim, out int userId)) return BadRequest("Invalid UserId claim");

//            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
//            if (user == null) return NotFound();

//            return Ok(user);
//        }

//        [HttpGet("all-users")]
//        [Authorize(Roles = "Admin")]
//        public IActionResult GetAllUsersForAdmin() => Ok(_context.Users.ToList());
//    }
//}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Data;
using UserService.Models;

namespace UserService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserDbContext _context;

        public UserController(UserDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register([FromBody] User user)
        {
            if (_context.Users.Any(u => u.Email == user.Email))
            {
                return BadRequest(new { message = "Email already exists. Please use a different email." });
            }
            user.Role = "User"; // ✅ Default role
            user.RegistrationDate = DateTime.Now;
            _context.Users.Add(user);
            _context.SaveChanges();
            return Ok(new { message = "User registered successfully" });
        }
        //[HttpPost("validate")]
        //public IActionResult ValidateUser([FromBody] Login login)
        //{
        //    var user = _context.Users.FirstOrDefault(u => u.Email == login.Email && u.PasswordHash == login.Password);
        //    if (user == null) return Unauthorized("Invalid credentials");
        //    return Ok(new { user.Email, user.Role });
        //}


        [HttpGet("{id}")]
        [Authorize]
        public IActionResult GetUserById(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();
            return Ok(user);
        }
        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

            if (!int.TryParse(userIdClaim, out int userId)) return BadRequest("Invalid UserId claim");

            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null) return NotFound();

            return Ok(user);
        }

        [HttpGet("all-users")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllUsersForAdmin() => Ok(_context.Users.ToList());
    }
}