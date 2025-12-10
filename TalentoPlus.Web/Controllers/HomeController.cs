using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Web.Models;
using TalentoPlus.Web.Services.Interfaces;

namespace TalentoPlus.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly IAiService _aiService;

    public HomeController(ILogger<HomeController> logger, IEmployeeService employeeService, IDepartmentService departmentService, IAiService aiService)
    {
        _logger = logger;
        _employeeService = employeeService;
        _departmentService = departmentService;
        _aiService = aiService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public async Task<IActionResult> Dashboard()
    {
        var employees = await _employeeService.GetAllAsync();
        var departments = await _departmentService.GetAllAsync();

        var model = new
        {
            TotalEmployees = employees.Count(),
            TotalDepartments = departments.Count(),
            RecentEmployees = employees.OrderByDescending(e => e.Id).Take(5).ToList()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AskAi([FromBody] string question)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return BadRequest("La pregunta no puede estar vacía.");
        }

        var answer = await _aiService.ProcessQueryAsync(question);
        return Ok(new { answer });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
