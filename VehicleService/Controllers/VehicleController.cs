//////using Microsoft.AspNetCore.Authorization;
//////using Microsoft.AspNetCore.Mvc;
//////using VehicleService.Data;
//////using VehicleService.Models;

//////namespace VehicleService.Controllers
//////{
//////    [Route("api/[controller]")]
//////    [ApiController]
//////    [Authorize] // ✅ Protect all endpoints
//////    public class VehicleController : ControllerBase
//////    {
//////        private readonly VehicleDbContext _context;

//////        public VehicleController(VehicleDbContext context)
//////        {
//////            _context = context;
//////        }

//////        // POST: api/Vehicle
//////        [HttpPost]
//////        [Authorize(Roles = "User,Admin")]
//////        public IActionResult AddVehicle([FromBody] Vehicle vehicle)
//////        {
//////            if (!ModelState.IsValid) return BadRequest(ModelState);
//////            _context.Vehicles.Add(vehicle);
//////            _context.SaveChanges();
//////            return CreatedAtAction(nameof(GetVehicleById), new { id = vehicle.VehicleId }, vehicle);
//////        }

//////        // GET: api/Vehicle/{id}
//////        [HttpGet("{id}")]
//////        public IActionResult GetVehicleById(int id)
//////        {
//////            var vehicle = _context.Vehicles.Find(id);
//////            if (vehicle == null) return NotFound();
//////            return Ok(vehicle);
//////        }

//////        // GET: api/Vehicle
//////        [HttpGet]
//////        [Authorize(Roles = "Admin")]
//////        public IActionResult GetAllVehicles()
//////        {
//////            return Ok(_context.Vehicles.ToList());
//////        }

//////        // GET: api/Vehicle/user/{userId}
//////        [HttpGet("user/{userId}")]
//////        [Authorize(Roles = "User,Admin")]
//////        public IActionResult GetVehiclesByUser(int userId)
//////        {
//////            var vehicles = _context.Vehicles.Where(v => v.UserId == userId).ToList();
//////            return Ok(vehicles);
//////        }

//////        // PUT: api/Vehicle/{id}
//////        [HttpPut("{id}")]
//////        [Authorize(Roles = "User,Admin")]
//////        public IActionResult UpdateVehicle(int id, [FromBody] Vehicle updatedVehicle)
//////        {
//////            var vehicle = _context.Vehicles.Find(id);
//////            if (vehicle == null) return NotFound();

//////            vehicle.Make = updatedVehicle.Make;
//////            vehicle.Model = updatedVehicle.Model;
//////            vehicle.Year = updatedVehicle.Year;
//////            vehicle.RegistrationNumber = updatedVehicle.RegistrationNumber;

//////            _context.SaveChanges();
//////            return Ok(vehicle);
//////        }

//////        // DELETE: api/Vehicle/{id}
//////        [HttpDelete("{id}")]
//////        [Authorize(Roles = "Admin")]
//////        public IActionResult DeleteVehicle(int id)
//////        {
//////            var vehicle = _context.Vehicles.Find(id);
//////            if (vehicle == null) return NotFound();

//////            _context.Vehicles.Remove(vehicle);
//////            _context.SaveChanges();
//////            return NoContent();
//////        }
//////    }
//////}

////using Microsoft.AspNetCore.Authorization;
////using Microsoft.AspNetCore.Mvc;
////using Microsoft.EntityFrameworkCore;
////using VehicleService.Data;
////using VehicleService.Models;

////namespace VehicleService.Controllers
////{
////    [Route("api/[controller]")]
////    [ApiController]
////    public class VehicleController : ControllerBase
////    {
////        private readonly VehicleDbContext _context;

////        public VehicleController(VehicleDbContext context)
////        {
////            _context = context;
////        }

////        // ✅ Add Vehicle (User or Admin)
////        [HttpPost]
////        [Authorize(Roles = "User,Admin")]
////        public async Task<IActionResult> AddVehicle([FromBody] Vehicle vehicle)
////        {
////            if (!ModelState.IsValid) return BadRequest(ModelState);

////            await _context.Vehicles.AddAsync(vehicle);
////            await _context.SaveChangesAsync();

////            return CreatedAtAction(nameof(GetVehicleById), new { id = vehicle.VehicleId }, vehicle);
////        }

////        // ✅ Get Vehicle by ID (Authenticated)
////        [HttpGet("{id}")]
////        [Authorize(Roles = "User,Admin")]
////        public async Task<IActionResult> GetVehicleById(int id)
////        {
////            var vehicle = await _context.Vehicles.FindAsync(id);
////            if (vehicle == null) return NotFound();

////            // ✅ Restrict user from accessing others' vehicles
////            var loggedInUser = User.Identity?.Name;
////            if (!User.IsInRole("Admin") && vehicle.UserId.ToString() != loggedInUser)
////                return Forbid();

////            return Ok(vehicle);
////        }

////        // ✅ Get All Vehicles (Admin only)
////        [HttpGet]
////        [Authorize(Roles = "Admin")]
////        public async Task<IActionResult> GetAllVehicles(int page = 1, int pageSize = 10)
////        {
////            var vehicles = await _context.Vehicles
////                .Skip((page - 1) * pageSize)
////                .Take(pageSize)
////                .ToListAsync();

////            return Ok(vehicles);
////        }

////        // ✅ Get Vehicles by User (User or Admin)
////        [HttpGet("user/{userId}")]
////        [Authorize(Roles = "User,Admin")]
////        public async Task<IActionResult> GetVehiclesByUser(int userId)
////        {
////            if (!User.IsInRole("Admin") && userId.ToString() != User.Identity?.Name)
////                return Forbid();

////            var vehicles = await _context.Vehicles.Where(v => v.UserId == userId).ToListAsync();
////            return Ok(vehicles);
////        }

////        // ✅ Update Vehicle (User or Admin)
////        [HttpPut("{id}")]
////        [Authorize(Roles = "User,Admin")]
////        public async Task<IActionResult> UpdateVehicle(int id, [FromBody] Vehicle updatedVehicle)
////        {
////            if (!ModelState.IsValid) return BadRequest(ModelState);

////            var vehicle = await _context.Vehicles.FindAsync(id);
////            if (vehicle == null) return NotFound();

////            // ✅ Restrict user from updating others' vehicles
////            if (!User.IsInRole("Admin") && vehicle.UserId.ToString() != User.Identity?.Name)
////                return Forbid();

////            vehicle.Make = updatedVehicle.Make;
////            vehicle.Model = updatedVehicle.Model;
////            vehicle.Year = updatedVehicle.Year;
////            vehicle.RegistrationNumber = updatedVehicle.RegistrationNumber;

////            await _context.SaveChangesAsync();
////            return NoContent(); // ✅ Better than returning full object
////        }

////        // ✅ Delete Vehicle (Admin only)
////        [HttpDelete("{id}")]
////        [Authorize(Roles = "Admin")]
////        public async Task<IActionResult> DeleteVehicle(int id)
////        {
////            var vehicle = await _context.Vehicles.FindAsync(id);
////            if (vehicle == null) return NotFound();

////            _context.Vehicles.Remove(vehicle);
////            await _context.SaveChangesAsync();

////            return NoContent();
////        }
////    }
////}

//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using VehicleService.Data;
//using VehicleService.Models;

//namespace VehicleService.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class VehicleController : ControllerBase
//    {
//        private readonly VehicleDbContext _context;

//        public VehicleController(VehicleDbContext context)
//        {
//            _context = context;
//        }

//        // ✅ Add Vehicle (User or Admin)
//        [HttpPost]
//        [Authorize(Roles = "User,Admin")]
//        public async Task<IActionResult> AddVehicle([FromBody] Vehicle vehicle)
//        {
//            if (!ModelState.IsValid) return BadRequest(ModelState);

//            await _context.Vehicles.AddAsync(vehicle);
//            await _context.SaveChangesAsync();

//            return CreatedAtAction(nameof(GetVehicleById), new { id = vehicle.VehicleId }, vehicle);
//        }

//        // ✅ Get Vehicle by ID (Authenticated)
//        [HttpGet("{id}")]
//        [Authorize(Roles = "User,Admin")]
//        public async Task<IActionResult> GetVehicleById(int id)
//        {
//            var vehicle = await _context.Vehicles.FindAsync(id);
//            if (vehicle == null) return NotFound();

//            var loggedInUserId = User.FindFirst("UserId")?.Value;
//            if (!User.IsInRole("Admin") && loggedInUserId != vehicle.UserId.ToString())
//                return Forbid();

//            return Ok(vehicle);
//        }

//        // ✅ Get All Vehicles (Admin only)
//        [HttpGet]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> GetAllVehicles(int page = 1, int pageSize = 10)
//        {
//            var vehicles = await _context.Vehicles
//                .Skip((page - 1) * pageSize)
//                .Take(pageSize)
//                .ToListAsync();

//            return Ok(vehicles);
//        }

//        // ✅ Get Vehicles by User (User or Admin)
//        [HttpGet("user/{userId}")]
//        [Authorize(Roles = "User,Admin")]
//        public async Task<IActionResult> GetVehiclesByUser(int userId)
//        {
//            var loggedInUserId = User.FindFirst("UserId")?.Value;
//            if (!User.IsInRole("Admin") && loggedInUserId != userId.ToString())
//                return Forbid();

//            var vehicles = await _context.Vehicles.Where(v => v.UserId == userId).ToListAsync();
//            return Ok(vehicles);
//        }

//        // ✅ Update Vehicle (User or Admin)
//        [HttpPut("{id}")]
//        [Authorize(Roles = "User,Admin")]
//        public async Task<IActionResult> UpdateVehicle(int id, [FromBody] Vehicle updatedVehicle)
//        {
//            if (!ModelState.IsValid) return BadRequest(ModelState);

//            var vehicle = await _context.Vehicles.FindAsync(id);
//            if (vehicle == null) return NotFound();

//            var loggedInUserId = User.FindFirst("UserId")?.Value;
//            if (!User.IsInRole("Admin") && loggedInUserId != vehicle.UserId.ToString())
//                return Forbid();

//            vehicle.Make = updatedVehicle.Make;
//            vehicle.Model = updatedVehicle.Model;
//            vehicle.Year = updatedVehicle.Year;
//            vehicle.RegistrationNumber = updatedVehicle.RegistrationNumber;

//            await _context.SaveChangesAsync();
//            return NoContent();
//        }

//        // ✅ Delete Vehicle (Admin only)
//        [HttpDelete("{id}")]
//        [Authorize(Roles = "Admin")]
//        public async Task<IActionResult> DeleteVehicle(int id)
//        {
//            var vehicle = await _context.Vehicles.FindAsync(id);
//            if (vehicle == null) return NotFound();

//            _context.Vehicles.Remove(vehicle);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }
//    }
//}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using VehicleService.Data;
using VehicleService.Models;

namespace VehicleService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleController : ControllerBase
    {
        private readonly VehicleDbContext _context;

        public VehicleController(VehicleDbContext context)
        {
            _context = context;
        }

        // ✅ Add Vehicle (User or Admin)
        [HttpPost]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> AddVehicle([FromBody] Vehicle vehicle)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _context.Vehicles.AddAsync(vehicle);
            await _context.SaveChangesAsync();

            await LogAction("Add", vehicle.VehicleId, JsonSerializer.Serialize(vehicle));

            return CreatedAtAction(nameof(GetVehicleById), new { id = vehicle.VehicleId }, vehicle);
        }

        // ✅ Get Vehicle by ID
        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> GetVehicleById(int id)
        {
            var vehicle = await _context.Vehicles.FirstOrDefaultAsync(v => v.VehicleId == id && !v.IsDeleted);
            if (vehicle == null) return NotFound();

            var loggedInUserId = User.FindFirst("UserId")?.Value;
            if (!User.IsInRole("Admin") && loggedInUserId != vehicle.UserId.ToString())
                return Forbid();

            return Ok(vehicle);
        }

        // ✅ Get All Vehicles (Admin only)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllVehicles(int page = 1, int pageSize = 10)
        {
            var vehicles = await _context.Vehicles
                .Where(v => !v.IsDeleted)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(vehicles);
        }

        // ✅ Get Vehicles by User
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> GetVehiclesByUser(int userId)
        {
            var loggedInUserId = User.FindFirst("UserId")?.Value;
            if (!User.IsInRole("Admin") && loggedInUserId != userId.ToString())
                return Forbid();

            var vehicles = await _context.Vehicles.Where(v => v.UserId == userId && !v.IsDeleted).ToListAsync();
            return Ok(vehicles);
        }

        // ✅ Update Vehicle
        [HttpPut("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> UpdateVehicle(int id, [FromBody] Vehicle updatedVehicle)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null || vehicle.IsDeleted) return NotFound();

            var loggedInUserId = User.FindFirst("UserId")?.Value;
            if (!User.IsInRole("Admin") && loggedInUserId != vehicle.UserId.ToString())
                return Forbid();

            var oldData = JsonSerializer.Serialize(vehicle);

            vehicle.Make = updatedVehicle.Make;
            vehicle.Model = updatedVehicle.Model;
            vehicle.Year = updatedVehicle.Year;
            vehicle.RegistrationNumber = updatedVehicle.RegistrationNumber;

            await _context.SaveChangesAsync();

            await LogAction("Update", id, $"Old: {oldData}, New: {JsonSerializer.Serialize(updatedVehicle)}");

            return NoContent();
        }

        // ✅ Soft Delete Vehicle
        //[HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> DeleteVehicle(int id)
        //{
        //    var vehicle = await _context.Vehicles.FindAsync(id);
        //    if (vehicle == null || vehicle.IsDeleted) return NotFound();

        //    vehicle.IsDeleted = true;
        //    await _context.SaveChangesAsync();

        //    await LogAction("SoftDelete", id, JsonSerializer.Serialize(vehicle));

        //    return NoContent();
        //}
        [HttpDelete("{id}")]
        [Authorize(Roles = "User,Admin")] // ✅ Allow both
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null || vehicle.IsDeleted) return NotFound();

            var loggedInUserId = User.FindFirst("UserId")?.Value;
            if (!User.IsInRole("Admin") && loggedInUserId != vehicle.UserId.ToString())
                return Forbid(); // ✅ Prevent deleting others' vehicles

            vehicle.IsDeleted = true; // ✅ Soft delete
            await _context.SaveChangesAsync();

            await LogAction("SoftDelete", id, JsonSerializer.Serialize(vehicle));

            return NoContent();
        }
        // ✅ Audit Logging Helper
        //private async Task LogAction(string action, int vehicleId, string details)
        //{
        //    var auditLog = new AuditLog
        //    {
        //        Action = action,
        //        PerformedBy = User.Identity?.Name ?? "System",
        //        Timestamp = DateTime.UtcNow,
        //        Details = $"VehicleId: {vehicleId}, {details}"
        //    };

        //    await _context.AuditLogs.AddAsync(auditLog);
        //    await _context.SaveChangesAsync();
        //}

        private async Task LogAction(string action, int vehicleId, string details)
        {
            var userName = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ?? "Unknown";
            var userRole = User.FindFirst("role")?.Value
               ?? User.FindFirst(ClaimTypes.Role)?.Value
               ?? "Unknown";
            

            var auditLog = new AuditLog
            {
                Action = action,
                PerformedBy = $"{userName} ({userRole})", // Example: admin@example.com (Admin)
                Timestamp = DateTime.UtcNow,
                Details = $"VehicleId: {vehicleId}, {details}"
            };

            await _context.AuditLogs.AddAsync(auditLog);
            await _context.SaveChangesAsync();
        }
    }
}