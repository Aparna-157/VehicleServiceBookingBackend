using Microsoft.EntityFrameworkCore;
using ServiceCenterService.Models;
using System.Collections.Generic;

namespace ServiceCenterService.Data
{
    public class ServiceCenterDbContext:DbContext
    {
        public ServiceCenterDbContext(DbContextOptions<ServiceCenterDbContext> options) : base(options) { }

        public DbSet<ServiceCenter> ServiceCenters { get; set; }
        public DbSet<Mechanic> Mechanics { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<MechanicServiceType> MechanicServiceTypes { get; set; }
    }
}
