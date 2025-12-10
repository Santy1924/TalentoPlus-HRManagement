using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Api.DTOs;
using TalentoPlus.Api.Services.Interfaces;

namespace TalentoPlus.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IEmployeeService _employeeService;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthService authService, IEmployeeService employeeService, IConfiguration configuration)
        {
            _authService = authService;
            _employeeService = employeeService;
            _configuration = configuration;
        }

        /// <summary>
        /// POST /api/auth/login - Employee login (Public endpoint)
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var token = await _authService.AuthenticateEmployeeAsync(
                loginDto.Document,
                loginDto.Email,
                loginDto.Password
            );

            if (token == null)
            {
                return Unauthorized(new { message = "Credenciales inválidas" });
            }

            // Get employee info for response
            var employee = await _employeeService.GetByDocumentAndEmailAsync(loginDto.Document, loginDto.Email);
            
            var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60");

            return Ok(new LoginResponseDto
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes),
                EmployeeId = employee!.Id,
                FullName = $"{employee.FirstName} {employee.LastName}"
            });
        }
    }
}
