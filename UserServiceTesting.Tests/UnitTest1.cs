using NUnit.Framework;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using UserService.Controllers;
using UserService.Models;

using UserService.Data;
using System.Linq;
using UserServiceTesting.Tests.Helper;

namespace UserServiceTesting.Tests
{
    [TestFixture]
    public class UserControllerTests
    {
        private UserController _controller;
        private UserDbContext _context;

        [SetUp]
        public void Setup()
        {
            _context = DbContextMockHelpers.GetInMemoryDbContext();
            _controller = new UserController(_context);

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
            _context?.Dispose();
        }

        [Test]
        public void Register_NewUser_ReturnsOk()
        {
            var login = new Login
            {
                Email = "newuser@example.com",
                Password = "password123"
            };

            var result = _controller.Register(login);

            Assert.IsInstanceOf<OkObjectResult>(result);
            Assert.AreEqual(1, _context.Users.Count());
        }
        [Test]
        public void Register_ExistingEmail_ReturnsBadRequest()
        {
            // Add existing user with all required fields
            var existingUser = new User
            {
                Email = "existing@example.com",
                PasswordHash = "pass",
                Name = "Existing User",
                Phone = "1234567890",
                Address = "Some Address",
                Role = "User",
                RegistrationDate = DateTime.Now
            };

            _context.Users.Add(existingUser);
            _context.SaveChanges();

            // Attempt to register with the same email
            var login = new Login
            {
                Email = "existing@example.com",
                Password = "password123"
            };

            var result = _controller.Register(login);

            Assert.IsInstanceOf<BadRequestObjectResult>(result);
        }


        [Test]
        public void ValidateUser_ValidCredentials_ReturnsOk()
        {
            var user = new User
            {
                Email = "valid@example.com",
                PasswordHash = "pass",
                Name = "Valid User",
                Phone = "1234567890",
                Address = "Test Address",
                Role = "User",
                RegistrationDate = DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var login = new Login
            {
                Email = "valid@example.com",
                Password = "pass"
            };

            var result = _controller.ValidateUser(login);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var returnedUser = (result as OkObjectResult)?.Value;
            Assert.IsNotNull(returnedUser);
        }


        [Test]
        public void ValidateUser_InvalidCredentials_ReturnsUnauthorized()
        {
            var login = new Login
            {
                Email = "invalid@example.com",
                Password = "wrong"
            };

            var result = _controller.ValidateUser(login);

            Assert.IsInstanceOf<UnauthorizedObjectResult>(result);
        }

        [Test]
        public void GetUserById_ValidId_ReturnsUser()
        {
            var user = new User
            {
                UserId = 1,
                Email = "user@example.com",
                PasswordHash = "pass",
                Name = "Test User",
                Phone = "1234567890",
                Address = "Test Address",
                Role = "User",
                RegistrationDate = DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var result = _controller.GetUserById(1);

            Assert.IsInstanceOf<OkObjectResult>(result);
            var returnedUser = (result as OkObjectResult)?.Value;
            Assert.IsNotNull(returnedUser);
        }


        [Test]
        public void GetUserById_InvalidId_ReturnsNotFound()
        {
            var result = _controller.GetUserById(999);

            Assert.IsInstanceOf<NotFoundResult>(result);
        }

        [Test]
        public void GetCurrentUser_ValidClaim_ReturnsUser()
        {
            var user = new User
            {
                UserId = 1,
                Email = "user@example.com",
                PasswordHash = "pass",
                Name = "Test User",
                Phone = "1234567890",
                Address = "Test Address",
                Role = "User",
                RegistrationDate = DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            var result = _controller.GetCurrentUser();

            Assert.IsInstanceOf<OkObjectResult>(result);
            var returnedUser = (result as OkObjectResult)?.Value;
            Assert.IsNotNull(returnedUser);
        }

        [Test]
        public void UpdateProfile_ValidUser_UpdatesSuccessfully()
        {
            // Create and save a valid user with all required fields
            var user = new User
            {
                UserId = 1,
                Email = "user@example.com",
                PasswordHash = "pass",
                Name = "Original Name",
                Phone = "0000000000",
                Address = "Original Address",
                Role = "User",
                RegistrationDate = DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            // Prepare updated user data
            var updatedUser = new User
            {
                Name = "Updated Name",
                Email = "user@example.com",
                Phone = "1234567890",
                Address = "New Address"
            };

            var result = _controller.UpdateProfile(updatedUser);

            Assert.IsInstanceOf<OkObjectResult>(result);

            var savedUser = _context.Users.Find(1);
            Assert.AreEqual("Updated Name", savedUser.Name);
            Assert.AreEqual("1234567890", savedUser.Phone);
            Assert.AreEqual("New Address", savedUser.Address);
        }

    }
}
