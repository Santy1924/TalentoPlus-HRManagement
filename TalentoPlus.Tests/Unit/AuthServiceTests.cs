using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using TalentoPlus.Api.Data;
using TalentoPlus.Api.Data.Entity;
using TalentoPlus.Api.Data.Entity.Enums;
using TalentoPlus.Api.Services;
using Xunit;

namespace TalentoPlus.Tests.Unit
{
    [Trait("Category", "Unit")]
    public class AuthServiceTests
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;

        public AuthServiceTests()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new ApplicationDbContext(options);

            // Setup configuration
            var inMemorySettings = new Dictionary<string, string>
            {
                {"Jwt:SecretKey", "TalentoPlus-Test-SecretKey-MinLength32Characters!"},
                {"Jwt:Issuer", "TalentoPlusTest"},
                {"Jwt:Audience", "TalentoPlusTestEmployees"},
                {"Jwt:ExpirationMinutes", "60"}
            };

            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings!)
                .Build();
        }

        [Fact]
        public void GenerateJwtToken_ShouldReturnValidToken()
        {
            // Arrange
            var authService = new AuthService(_context, _configuration);
            var employee = new Employee
            {
                Id = 1,
                FirstName = "Test",
                LastName = "User",
                Document = "123456789",
                Email = "test@example.com",
                Phone = "1234567890",
                BirthDate = DateTime.Now.AddYears(-25),
                Position = "Developer",
                Salary = 5000,
                StartDate = DateTime.Now,
                EducationLevel = EducationLevel.Professional,
                DepartmentId = 1
            };

            // Act
            var token = authService.GenerateJwtToken(employee);

            // Assert
            Assert.NotNull(token);
            Assert.NotEmpty(token);

            // Verify token structure (JWT has 3 parts separated by dots)
            var tokenParts = token.Split('.');
            Assert.Equal(3, tokenParts.Length);

            // Decode and verify token claims
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            Assert.Equal("1", jwtToken.Claims.First(c => c.Type == JwtRegisteredClaimNames.Sub).Value);
            Assert.Equal("test@example.com", jwtToken.Claims.First(c => c.Type == JwtRegisteredClaimNames.Email).Value);
            Assert.Equal("123456789", jwtToken.Claims.First(c => c.Type == "document").Value);
            Assert.Equal("TalentoPlusTest", jwtToken.Issuer);
            Assert.Equal("TalentoPlusTestEmployees", jwtToken.Audiences.First());
        }

        [Fact]
        public async Task AuthenticateEmployeeAsync_WithValidCredentials_ShouldReturnToken()
        {
            // Arrange
            var authService = new AuthService(_context, _configuration);
            var department = new Department { Id = 1, Name = "IT" };
            _context.Departments.Add(department);

            var employee = new Employee
            {
                Id = 1,
                FirstName = "Test",
                LastName = "User",
                Document = "123456789",
                Email = "test@example.com",
                Phone = "1234567890",
                BirthDate = DateTime.Now.AddYears(-25),
                Position = "Developer",
                Salary = 5000,
                StartDate = DateTime.Now,
                EducationLevel = EducationLevel.Professional,
                DepartmentId = 1,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123")
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Act
            var token = await authService.AuthenticateEmployeeAsync("123456789", "test@example.com", "password123");

            // Assert
            Assert.NotNull(token);
            Assert.NotEmpty(token);
        }

        [Fact]
        public async Task AuthenticateEmployeeAsync_WithInvalidPassword_ShouldReturnNull()
        {
            // Arrange
            var authService = new AuthService(_context, _configuration);
            var department = new Department { Id = 1, Name = "IT" };
            _context.Departments.Add(department);

            var employee = new Employee
            {
                Id = 1,
                FirstName = "Test",
                LastName = "User",
                Document = "123456789",
                Email = "test@example.com",
                Phone = "1234567890",
                BirthDate = DateTime.Now.AddYears(-25),
                Position = "Developer",
                Salary = 5000,
                StartDate = DateTime.Now,
                EducationLevel = EducationLevel.Professional,
                DepartmentId = 1,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123")
            };
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Act
            var token = await authService.AuthenticateEmployeeAsync("123456789", "test@example.com", "wrongpassword");

            // Assert
            Assert.Null(token);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
