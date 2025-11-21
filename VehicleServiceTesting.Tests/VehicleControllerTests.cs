






using NUnit.Framework;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using VehicleService.Controllers;
using VehicleService.Models;
using VehicleServiceTesting.Helpers;
using VehicleService.Data;

namespace VehicleServiceTesting.Tests
{
    [TestFixture]
    public class VehicleControllerTests
    {
        private VehicleController _controller;
        private VehicleDbContext _context;

        [SetUp]
        public void Setup()
        {
            _context = DbContextMockHelper.GetInMemoryDbContext(); // ✅ Assign to field

            _controller = new VehicleController(_context);

            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim("UserId", "1"),
                new Claim(ClaimTypes.Role, "User"),
                new Claim(ClaimTypes.Name, "user@example.com")
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose(); // ✅ Dispose after each test
        }

        [Test]
        public async Task AddVehicle_ValidInput_ReturnsCreatedResult()
        {
            var vehicle = new Vehicle
            {
                UserId = 1,
                Make = "Hyundai",
                Model = "i20",
                Year = 2021,
                RegistrationNumber = "TN01XY1234"
            };

            var result = await _controller.AddVehicle(vehicle);

            Assert.IsInstanceOf<CreatedAtActionResult>(result);
            var createdVehicle = (result as CreatedAtActionResult)?.Value as Vehicle;
            Assert.IsNotNull(createdVehicle);
            Assert.AreEqual("Hyundai", createdVehicle.Make);
        }

        [Test]
        public async Task GetVehicleById_OwnerAccess_ReturnsVehicle()
        {
            var vehicle = new Vehicle
            {
                UserId = 1,
                Make = "Honda",
                Model = "City",
                Year = 2020,
                RegistrationNumber = "TN02AB5678"
            };

            var addResult = await _controller.AddVehicle(vehicle);
            var createdVehicle = (addResult as CreatedAtActionResult)?.Value as Vehicle;
            Assert.IsNotNull(createdVehicle);

            var result = await _controller.GetVehicleById(createdVehicle.VehicleId);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var returnedVehicle = (result as OkObjectResult)?.Value as Vehicle;
            Assert.AreEqual(createdVehicle.VehicleId, returnedVehicle.VehicleId);
        }

        [Test]
        public async Task DeleteVehicle_OwnerAccess_SoftDeletesVehicle()
        {
            var vehicle = new Vehicle
            {
                UserId = 1,
                Make = "Ford",
                Model = "EcoSport",
                Year = 2019,
                RegistrationNumber = "TN03CD7890"
            };

            var addResult = await _controller.AddVehicle(vehicle);
            var createdVehicle = (addResult as CreatedAtActionResult)?.Value as Vehicle;

            Assert.IsNotNull(createdVehicle);
            Assert.AreNotEqual(0, createdVehicle.VehicleId);

            var deleteResult = await _controller.DeleteVehicle(createdVehicle.VehicleId);

            Assert.IsInstanceOf<NoContentResult>(deleteResult);

            var deletedVehicle = await _context.Vehicles.FindAsync(createdVehicle.VehicleId);
            Assert.IsNotNull(deletedVehicle);
            Assert.IsTrue(deletedVehicle.IsDeleted);
        }
    }
}
