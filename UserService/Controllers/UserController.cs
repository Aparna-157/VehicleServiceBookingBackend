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

        [HttpPut("update")]
        [Authorize]
        public IActionResult UpdateProfile([FromBody] User updatedUser)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return Unauthorized();

            if (!int.TryParse(userIdClaim, out int userId)) return BadRequest("Invalid UserId claim");

            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null) return NotFound();

            // Update allowed fields
            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Phone = updatedUser.Phone;
            user.Address = updatedUser.Address;

            _context.SaveChanges();
            return Ok(new { message = "Profile updated successfully" });
        }


        [HttpGet("all-users")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAllUsersForAdmin() => Ok(_context.Users.ToList());
    }
}

//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using UserService.Data;
//using UserService.Models;
//using log4net;
//using System.Reflection;
//// Removed: using BCrypt.Net;

//namespace UserService.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UserController : ControllerBase
//    {
//        private static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
//        private readonly UserDbContext _context;

//        public UserController(UserDbContext context)
//        {
//            _context = context;
//            _log.Info("UserController initialized successfully and listening.");
//        }

//        // --- User Registration Endpoint ---
//        [HttpPost("register")]
//        [AllowAnonymous]
//        public IActionResult Register([FromBody] Login registrationData)
//        {
//            _log.Info($"Attempting to register new user with Email: {registrationData.Email}");

//            if (_context.Users.Any(u => u.Email == registrationData.Email))
//            {
//                _log.Warn($"Registration failed for email: {registrationData.Email}. Email already exists.");
//                return BadRequest(new { message = "Email already exists. Please use a different email." });
//            }

//            try
//            {
//                // 1. Create the User entity
//                var user = new User
//                {
//                    Email = registrationData.Email,
//                    // ⚠️ Storing PLAIN TEXT PASSWORD in the PasswordHash field as requested ⚠️
//                    PasswordHash = registrationData.Password,
//                    Role = "User", // Default role
//                    RegistrationDate = DateTime.Now,
//                    Name = "New User",
//                    Phone = "N/A",
//                    Address = "N/A"
//                };

//                _context.Users.Add(user);
//                _context.SaveChanges();
//                _log.Info($"User registered successfully. User ID: {user.UserId}, Email: {user.Email}");
//                return Ok(new { message = "User registered successfully" });
//            }
//            catch (Exception ex)
//            {
//                _log.Error($"Error during user registration for email: {registrationData.Email}", ex);
//                return StatusCode(500, new { message = "An error occurred during registration." });
//            }
//        }
//        // --- User Validation/Login Endpoint ---
//        [HttpPost("validate")]
//        [AllowAnonymous]
//        public IActionResult ValidateUser([FromBody] Login login)
//        {
//            _log.Info($"Attempting user login for Email: {login.Email}");

//            // 1. Find the user by email AND compare the PLAIN TEXT password
//            var user = _context.Users.FirstOrDefault(
//                // ⚠️ Direct plain text comparison in the database query ⚠️
//                u => u.Email == login.Email && u.PasswordHash == login.Password
//            );

//            if (user == null)
//            {
//                _log.Warn($"Login failed: Invalid credentials for Email: {login.Email}");
//                return Unauthorized("Invalid credentials");
//            }

//            // Log the success
//            _log.Info($"Login successful for User: {user.Name} (Email: {user.Email}, Role: {user.Role})");

//            return Ok(new { user.Email, user.Role, user.UserId });
//        }


//        // --- Get User By Id Endpoint ---
//        [HttpGet("{id}")]
//        [Authorize]
//        public IActionResult GetUserById(int id)
//        {
//            _log.Debug($"Fetching user by ID: {id}");
//            var user = _context.Users.Find(id);
//            if (user == null)
//            {
//                _log.Warn($"User not found for ID: {id}");
//                return NotFound();
//            }
//            // IMPORTANT: Still avoid returning the 'PasswordHash' field, even though it's now plain text
//            var safeUser = new { user.UserId, user.Name, user.Email, user.Phone, user.Address, user.RegistrationDate, user.Role };
//            _log.Info($"Successfully retrieved user ID: {id}");
//            return Ok(safeUser);
//        }

//        // --- Get Current User Endpoint ---
//        [HttpGet("me")]
//        [Authorize]
//        public IActionResult GetCurrentUser()
//        {
//            _log.Debug("Attempting to get current user profile (GET api/user/me).");
//            var userIdClaim = User.FindFirst("UserId")?.Value;

//            if (string.IsNullOrEmpty(userIdClaim))
//            {
//                _log.Warn("CurrentUser failed: UserId claim is missing or empty.");
//                return Unauthorized();
//            }

//            if (!int.TryParse(userIdClaim, out int userId))
//            {
//                _log.Error($"CurrentUser failed: Invalid UserId claim format: {userIdClaim}");
//                return BadRequest("Invalid UserId claim");
//            }

//            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
//            if (user == null)
//            {
//                _log.Error($"CurrentUser failed: User with ID {userId} found in token but not in database.");
//                return NotFound();
//            }

//            var safeUser = new { user.UserId, user.Name, user.Email, user.Phone, user.Address, user.RegistrationDate, user.Role };
//            _log.Info($"Successfully retrieved current user ID: {userId}");
//            return Ok(safeUser);
//        }

//        // --- Update Profile Endpoint ---
//        [HttpPut("update")]
//        [Authorize]
//        public IActionResult UpdateProfile([FromBody] User updatedUser)
//        {
//            var userIdClaim = User.FindFirst("UserId")?.Value;

//            if (string.IsNullOrEmpty(userIdClaim))
//            {
//                _log.Warn("UpdateProfile failed: UserId claim is missing or empty.");
//                return Unauthorized();
//            }

//            if (!int.TryParse(userIdClaim, out int userId))
//            {
//                _log.Error($"UpdateProfile failed: Invalid UserId claim format: {userIdClaim}");
//                return BadRequest("Invalid UserId claim");
//            }

//            _log.Info($"Attempting to update profile for User ID: {userId}");

//            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
//            if (user == null)
//            {
//                _log.Error($"UpdateProfile failed: User with ID {userId} not found.");
//                return NotFound();
//            }

//            // Ensure the user is only updating allowed fields
//            user.Name = updatedUser.Name;
//            user.Email = updatedUser.Email;
//            user.Phone = updatedUser.Phone;
//            user.Address = updatedUser.Address;

//            try
//            {
//                _context.SaveChanges();
//                _log.Info($"Profile updated successfully for User ID: {userId}");
//                return Ok(new { message = "Profile updated successfully" });
//            }
//            catch (Exception ex)
//            {
//                _log.Error($"Error updating profile for User ID: {userId}", ex);
//                return StatusCode(500, new { message = "An error occurred during profile update." });
//            }
//        }

//        // --- Get All Users Endpoint (Admin Only) ---
//        [HttpGet("all-users")]
//        [Authorize(Roles = "Admin")]
//        public IActionResult GetAllUsersForAdmin()
//        {
//            _log.Info("Admin is requesting a list of all users.");

//            // IMPORTANT: Select the data to exclude the PasswordHash
//            var safeUsers = _context.Users
//                .Select(u => new
//                {
//                    u.UserId,
//                    u.Name,
//                    u.Email,
//                    u.Phone,
//                    u.Address,
//                    u.RegistrationDate,
//                    u.Role
//                })
//                .ToList();

//            return Ok(safeUsers);
//        }
//    }
//}