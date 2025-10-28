using BookingService.cs.Models;
using Microsoft.EntityFrameworkCore;

namespace BookingService.cs.Data
{
    public class BookingDbContext:DbContext

    {
        public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options) { }

        public DbSet<Booking> Bookings { get; set; }
    }
}
