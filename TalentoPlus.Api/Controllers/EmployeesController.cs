using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Api.Data.Entity;
using TalentoPlus.Api.Data.Entity.Enums;
using TalentoPlus.Api.DTOs;
using TalentoPlus.Api.Services.Interfaces;
using BCrypt.Net;

namespace TalentoPlus.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IEmailService _emailService;
        private readonly IAuthService _authService;
        private readonly IPdfService _pdfService;

        public EmployeesController(
            IEmployeeService employeeService,
            IDepartmentService departmentService,
            IEmailService emailService,
            IAuthService authService,
            IPdfService pdfService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _emailService = emailService;
            _authService = authService;
            _pdfService = pdfService;
        }

        /// <summary>
        /// POST /api/employees/register - Self-registration (Public endpoint)
        /// </summary>
        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] RegisterEmployeeDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if employee already exists
            var existingEmployee = await _employeeService.GetByDocumentAndEmailAsync(
                registerDto.Document,
                registerDto.Email
            );

            if (existingEmployee != null)
            {
                return Conflict(new { message = "Ya existe un empleado con ese documento y correo" });
            }

            // Verify department exists
            var department = await _departmentService.GetByIdAsync(registerDto.DepartmentId);
            if (department == null)
            {
                return BadRequest(new { message = "El departamento especificado no existe" });
            }

            // Create employee
            var employee = new Employee
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Document = registerDto.Document,
                Email = registerDto.Email,
                Phone = registerDto.Phone,
                BirthDate = registerDto.BirthDate,
                Position = registerDto.Position,
                DepartmentId = registerDto.DepartmentId,
                StartDate = DateTime.UtcNow,
                Salary = 0, // Default salary, can be updated by admin later
                EducationLevel = EducationLevel.Secondary, // Default
                Status = EmployeeStatus.Active,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password)
            };

            await _employeeService.CreateAsync(employee);

            // Send welcome email
            try
            {
                await _emailService.SendWelcomeEmailAsync(
                    employee.Email,
                    $"{employee.FirstName} {employee.LastName}"
                );
            }
            catch (Exception ex)
            {
                // Log error but don't fail registration
                Console.WriteLine($"Error sending welcome email: {ex.Message}");
            }

            return CreatedAtAction(
                nameof(GetMyInfo),
                new { },
                new { message = "Registro exitoso. Se ha enviado un correo de bienvenida." }
            );
        }

        /// <summary>
        /// GET /api/employees/me - Get current employee info (Protected endpoint)
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<EmployeeInfoDto>> GetMyInfo()
        {
            var employeeId = _authService.GetEmployeeIdFromToken(User);
            if (employeeId == null)
            {
                return Unauthorized(new { message = "Token inválido" });
            }

            var employee = await _employeeService.GetByIdAsync(employeeId.Value);
            if (employee == null)
            {
                return NotFound(new { message = "Empleado no encontrado" });
            }

            var employeeDto = new EmployeeInfoDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Document = employee.Document,
                Email = employee.Email,
                Phone = employee.Phone,
                BirthDate = employee.BirthDate,
                Position = employee.Position,
                Salary = employee.Salary,
                StartDate = employee.StartDate,
                EducationLevel = employee.EducationLevel,
                Status = employee.Status,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department?.Name ?? "N/A"
            };

            return Ok(employeeDto);
        }

        /// <summary>
        /// GET /api/employees/me/cv - Download employee CV as PDF (Protected endpoint)
        /// </summary>
        [HttpGet("me/cv")]
        [Authorize]
        public async Task<ActionResult> DownloadMyCv()
        {
            var employeeId = _authService.GetEmployeeIdFromToken(User);
            if (employeeId == null)
            {
                return Unauthorized(new { message = "Token inválido" });
            }

            var employee = await _employeeService.GetByIdAsync(employeeId.Value);
            if (employee == null)
            {
                return NotFound(new { message = "Empleado no encontrado" });
            }

            var pdfBytes = await _pdfService.GenerateEmployeeCvPdfAsync(employee);

            return File(
                pdfBytes,
                "application/pdf",
                $"CV_{employee.FirstName}_{employee.LastName}.pdf"
            );
        }
    }
}
