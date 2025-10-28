//using BookingService.cs.Data;
//using BookingService.cs.Models;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace BookingService.cs.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class BookingController : ControllerBase
//    {

//        private readonly BookingDbContext _context;

//        public BookingController(BookingDbContext context)
//        {
//            _context = context;
//        }

//        // ✅ Create Booking
//        [HttpPost]
//        public IActionResult CreateBooking([FromBody] Booking booking)
//        {
//            _context.Bookings.Add(booking);
//            _context.SaveChanges();
//            return CreatedAtAction(nameof(GetBookingById), new { id = booking.BookingId }, booking);
//        }

//        // ✅ Get Booking by ID
//        [HttpGet("{id}")]
//        public IActionResult GetBookingById(int id)
//        {
//            var booking = _context.Bookings.Find(id);
//            if (booking == null) return NotFound();
//            return Ok(booking);
//        }

//        // ✅ Get All Bookings
//        [HttpGet]
//        public IActionResult GetAllBookings()
//        {
//            return Ok(_context.Bookings.ToList());
//        }

//    }
//}


using BookingService.cs.Data;
using BookingService.cs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingService.cs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly BookingDbContext _context;

        private readonly IHttpClientFactory _httpClientFactory;

        public BookingController(BookingDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        // ✅ Create Booking
        [HttpPost]
        public IActionResult CreateBooking([FromBody] Booking booking)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            booking.Status = "Pending"; // Default status
            _context.Bookings.Add(booking);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetBookingById), new { id = booking.BookingId }, booking);
        }

        // ✅ Get Booking by ID
        [HttpGet("{id}")]
        public IActionResult GetBookingById(int id)
        {
            var booking = _context.Bookings.Find(id);
            if (booking == null) return NotFound();
            return Ok(booking);
        }

        // ✅ Get All Active Bookings
        [HttpGet]
        public IActionResult GetAllBookings()
        {
            var bookings = _context.Bookings.Where(b => b.Status != "Canceled").ToList();
            return Ok(bookings);
        }

        // ✅ Update Booking
        [HttpPut("{id}")]
        public IActionResult UpdateBooking(int id, [FromBody] Booking updatedBooking)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var booking = _context.Bookings.Find(id);
            if (booking == null) return NotFound();

            booking.Date = updatedBooking.Date;
            booking.TimeSlot = updatedBooking.TimeSlot;
            booking.Status = updatedBooking.Status;

            _context.SaveChanges();
            return Ok(booking);
        }

        // ✅ Cancel Booking
        [HttpDelete("{id}")]
        public IActionResult CancelBooking(int id)
        {
            var booking = _context.Bookings.Find(id);
            if (booking == null) return NotFound();

            booking.Status = "Canceled";
            _context.SaveChanges();
            return NoContent();
        }

        // ✅ Get Booking Details with External Data (User, Vehicle, ServiceCenter)
        [HttpGet("details/{id}")]
        public async Task<IActionResult> GetBookingDetails(int id)
        {
            var booking = _context.Bookings.Find(id);
            if (booking == null) return NotFound();

            using var httpClient = new HttpClient();

            var userResponse = await httpClient.GetAsync($"http://user-service/api/users/{booking.UserId}");
            var userData = await userResponse.Content.ReadFromJsonAsync<dynamic>();

            var vehicleResponse = await httpClient.GetAsync($"http://vehicle-service/api/vehicles/{booking.VehicleId}");
            var vehicleData = await vehicleResponse.Content.ReadFromJsonAsync<dynamic>();

            var serviceResponse = await httpClient.GetAsync($"http://service-service/api/servicecenter/{booking.ServiceCenterId}");
            var serviceData = await serviceResponse.Content.ReadFromJsonAsync<dynamic>();

            var dto = new
            {
                booking.BookingId,
                UserName = userData?.name,
                VehicleModel = vehicleData?.model,
                ServiceCenterName = serviceData?.name,
                booking.Date,
                booking.TimeSlot,
                booking.Status
            };

            return Ok(dto);
        }
    }
}