using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TalentoPlus.Api.Data;
using TalentoPlus.Api.Data.Entity;
using TalentoPlus.Api.DTOs;
using Xunit;

namespace TalentoPlus.Tests.Integration
{
    [Trait("Category", "Integration")]
    public class EmployeesApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public EmployeesApiTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // Remove the existing DbContext
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    // Add in-memory database for testing
                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDatabase");
                    });

                    // Seed test data
                    var sp = services.BuildServiceProvider();
                    using var scope = sp.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    context.Database.EnsureCreated();

                    // Add test department
                    if (!context.Departments.Any())
                    {
                        context.Departments.Add(new Department { Id = 1, Name = "Test Department" });
                        context.SaveChanges();
                    }
                });
            });

            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task RegisterEmployee_WithValidData_ShouldReturn201Created()
        {
            // Arrange
            var registerDto = new RegisterEmployeeDto
            {
                FirstName = "Integration",
                LastName = "Test",
                Document = "INT123456",
                Email = "integration@test.com",
                Phone = "1234567890",
                BirthDate = DateTime.Now.AddYears(-25),
                Position = "Tester",
                DepartmentId = 1,
                Password = "Test123!"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/employees/register", registerDto);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetEmployeeInfo_WithoutToken_ShouldReturn401Unauthorized()
        {
            // Act
            var response = await _client.GetAsync("/api/employees/me");

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetEmployeeInfo_WithValidToken_ShouldReturn200OK()
        {
            // Arrange - First register an employee
            var registerDto = new RegisterEmployeeDto
            {
                FirstName = "Token",
                LastName = "Test",
                Document = "TOK123456",
                Email = "token@test.com",
                Phone = "1234567890",
                BirthDate = DateTime.Now.AddYears(-25),
                Position = "Developer",
                DepartmentId = 1,
                Password = "Test123!"
            };
            await _client.PostAsJsonAsync("/api/employees/register", registerDto);

            // Login to get token
            var loginDto = new LoginRequestDto
            {
                Document = "TOK123456",
                Email = "token@test.com",
                Password = "Test123!"
            };
            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
            var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();

            // Act - Use token to get employee info
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginResult!.Token);
            var response = await _client.GetAsync("/api/employees/me");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var employeeInfo = await response.Content.ReadFromJsonAsync<EmployeeInfoDto>();
            Assert.NotNull(employeeInfo);
            Assert.Equal("Token", employeeInfo.FirstName);
            Assert.Equal("TOK123456", employeeInfo.Document);
        }

        [Fact]
        public async Task DownloadCV_WithValidToken_ShouldReturnPdf()
        {
            // Arrange - Register and login
            var registerDto = new RegisterEmployeeDto
            {
                FirstName = "PDF",
                LastName = "Test",
                Document = "PDF123456",
                Email = "pdf@test.com",
                Phone = "1234567890",
                BirthDate = DateTime.Now.AddYears(-25),
                Position = "QA",
                DepartmentId = 1,
                Password = "Test123!"
            };
            await _client.PostAsJsonAsync("/api/employees/register", registerDto);

            var loginDto = new LoginRequestDto
            {
                Document = "PDF123456",
                Email = "pdf@test.com",
                Password = "Test123!"
            };
            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginDto);
            var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();

            // Act - Download CV
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", loginResult!.Token);
            var response = await _client.GetAsync("/api/employees/me/cv");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
            
            var pdfBytes = await response.Content.ReadAsByteArrayAsync();
            Assert.NotEmpty(pdfBytes);
            // PDF files start with %PDF
            Assert.Equal(0x25, pdfBytes[0]); // %
            Assert.Equal(0x50, pdfBytes[1]); // P
            Assert.Equal(0x44, pdfBytes[2]); // D
            Assert.Equal(0x46, pdfBytes[3]); // F
        }
    }
}
