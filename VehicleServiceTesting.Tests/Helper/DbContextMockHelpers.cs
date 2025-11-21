using Microsoft.EntityFrameworkCore;
using VehicleService.Data;

namespace VehicleServiceTesting.Helpers
{
    public static class DbContextMockHelper
    {
        public static VehicleDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<VehicleDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new VehicleDbContext(options);
        }
    }
}
