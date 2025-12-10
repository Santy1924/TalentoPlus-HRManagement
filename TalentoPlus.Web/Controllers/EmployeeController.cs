using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TalentoPlus.Web.Data.Entity;
using TalentoPlus.Web.Models;
using TalentoPlus.Web.Services.Interfaces;
using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

using Microsoft.AspNetCore.Authorization;

namespace TalentoPlus.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;

        public EmployeeController(IEmployeeService employeeService, IDepartmentService departmentService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
        }

        // GET: /Employee
        public async Task<IActionResult> Index()
        {
            var employees = await _employeeService.GetAllAsync();
            var vm = employees.Select(e => new EmployeeListViewModel
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Position = e.Position,
                DepartmentName = e.Department?.Name ?? string.Empty,
                Status = e.Status
            }).ToList();

            return View(vm);
        }

        // GET: /Employee/Create
        public async Task<IActionResult> Create()
        {
            var model = new EmployeeViewModel
            {
                Departments = (await _departmentService.GetAllAsync())
                               .Select(d => new SelectListItem(d.Name, d.Id.ToString()))
            };

            return View(model);
        }

        // POST: /Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Departments = (await _departmentService.GetAllAsync())
                                    .Select(d => new SelectListItem(d.Name, d.Id.ToString()));
                return View(model);
            }

            try
            {
                var entity = new Employee
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Document = model.Document,
                    Email = model.Email,
                    Phone = model.Phone,
                    BirthDate = DateTime.SpecifyKind(model.BirthDate, DateTimeKind.Utc),
                    Position = model.Position,
                    Salary = model.Salary,
                    StartDate = DateTime.SpecifyKind(model.StartDate, DateTimeKind.Utc),
                    EducationLevel = model.EducationLevel,
                    Status = model.Status,
                    DepartmentId = model.DepartmentId
                };

                await _employeeService.AddAsync(entity);
                TempData["Success"] = "Empleado creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating employee: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el empleado.");
                model.Departments = (await _departmentService.GetAllAsync())
                                    .Select(d => new SelectListItem(d.Name, d.Id.ToString()));
                return View(model);
            }
        }

        // GET: /Employee/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _employeeService.GetByIdAsync(id);
            if (entity == null) return NotFound();

            var vm = new EmployeeViewModel
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Document = entity.Document,
                Email = entity.Email,
                Phone = entity.Phone,
                BirthDate = entity.BirthDate,
                Position = entity.Position,
                Salary = entity.Salary,
                StartDate = entity.StartDate,
                EducationLevel = entity.EducationLevel,
                Status = entity.Status,
                DepartmentId = entity.DepartmentId,
                Departments = (await _departmentService.GetAllAsync()).Select(d => new SelectListItem(d.Name, d.Id.ToString()))
            };

            return View(vm);
        }

        // POST: /Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeViewModel model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                model.Departments = (await _departmentService.GetAllAsync()).Select(d => new SelectListItem(d.Name, d.Id.ToString()));
                return View(model);
            }

            try
            {
                var entity = await _employeeService.GetByIdAsync(id);
                if (entity == null) return NotFound();

                entity.FirstName = model.FirstName;
                entity.LastName = model.LastName;
                entity.Document = model.Document;
                entity.Email = model.Email;
                entity.Phone = model.Phone;
                entity.BirthDate = DateTime.SpecifyKind(model.BirthDate, DateTimeKind.Utc);
                entity.Position = model.Position;
                entity.Salary = model.Salary;
                entity.StartDate = DateTime.SpecifyKind(model.StartDate, DateTimeKind.Utc);
                entity.EducationLevel = model.EducationLevel;
                entity.Status = model.Status;
                entity.DepartmentId = model.DepartmentId;

                await _employeeService.UpdateAsync(entity);
                TempData["Success"] = "Empleado actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // TODO: logger.LogError(ex, "Error actualizando empleado");
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el empleado.");
                model.Departments = (await _departmentService.GetAllAsync()).Select(d => new SelectListItem(d.Name, d.Id.ToString()));
                return View(model);
            }
        }

        // GET: /Employee/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var entity = await _employeeService.GetByIdAsync(id);
            if (entity == null) return NotFound();

            var vm = new EmployeeViewModel
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Document = entity.Document,
                BirthDate = entity.BirthDate,
                Position = entity.Position,
                Salary = entity.Salary,
                StartDate = entity.StartDate,
                EducationLevel = entity.EducationLevel,
                Status = entity.Status,
                DepartmentId = entity.DepartmentId
            };

            return View(vm);
        }

        // GET: /Employee/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _employeeService.GetByIdAsync(id);
            if (entity == null) return NotFound();

            var vm = new EmployeeListViewModel
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Position = entity.Position,
                DepartmentName = entity.Department?.Name ?? string.Empty,
                Status = entity.Status
            };

            return View(vm);
        }

        // POST: /Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _employeeService.DeleteAsync(id);
                TempData["Success"] = "Empleado eliminado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // TODO: logger.LogError(ex, "Error eliminando empleado");
                TempData["Error"] = "No se pudo eliminar el empleado. Verifica dependencias.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Employee/Import
        public IActionResult Import()
        {
            return View();
        }

        // POST: /Employee/Import
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Por favor seleccione un archivo Excel válido.");
                return View();
            }

            // OfficeOpenXml.ExcelPackage.License.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            try
            {
                using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    using (var package = new OfficeOpenXml.ExcelPackage(stream))
                    {
                        var worksheet = package.Workbook.Worksheets[0];
                        var rowCount = worksheet.Dimension.Rows;

                        for (int row = 2; row <= rowCount; row++)
                        {
                            var document = worksheet.Cells[row, 3].Value?.ToString();
                            if (string.IsNullOrEmpty(document)) continue;

                            // LOGGING FOR DEBUGGING
                            Console.WriteLine($"Row {row}:");
                            Console.WriteLine($" - Col 1 (FirstName): {worksheet.Cells[row, 1].Value}");
                            Console.WriteLine($" - Col 2 (LastName): {worksheet.Cells[row, 2].Value}");
                            Console.WriteLine($" - Col 3 (Document): {worksheet.Cells[row, 3].Value}");
                            Console.WriteLine($" - Col 4 (Email): {worksheet.Cells[row, 4].Value}");
                            Console.WriteLine($" - Col 5 (Phone): {worksheet.Cells[row, 5].Value}");
                            Console.WriteLine($" - Col 6 (BirthDate): {worksheet.Cells[row, 6].Value}");
                            Console.WriteLine($" - Col 7 (Position): {worksheet.Cells[row, 7].Value}");
                            Console.WriteLine($" - Col 8 (Salary): {worksheet.Cells[row, 8].Value}");
                            Console.WriteLine($" - Col 9 (StartDate): {worksheet.Cells[row, 9].Value}");
                            Console.WriteLine($" - Col 10 (Dept): {worksheet.Cells[row, 10].Value}");

                            var existingEmployee = await _employeeService.GetByDocumentAsync(document);
                            if (existingEmployee != null) continue; // Skip if exists, or update logic here

                            var departmentName = worksheet.Cells[row, 10].Value?.ToString() ?? "General";
                            var department = await _departmentService.GetByNameAsync(departmentName);
                            if (department == null)
                            {
                                department = new Department { Name = departmentName };
                                await _departmentService.AddAsync(department);
                            }

                            try
                            {
                                var employee = new Employee
                                {
                                    FirstName = worksheet.Cells[row, 1].Value?.ToString() ?? "",
                                    LastName = worksheet.Cells[row, 2].Value?.ToString() ?? "",
                                    Document = document,
                                    Email = worksheet.Cells[row, 4].Value?.ToString() ?? "",
                                    Phone = worksheet.Cells[row, 5].Value?.ToString() ?? "",
                                    BirthDate = DateTime.SpecifyKind(worksheet.Cells[row, 6].GetValue<DateTime>(), DateTimeKind.Utc),
                                    Position = worksheet.Cells[row, 7].Value?.ToString() ?? "",
                                    Salary = Convert.ToDecimal(worksheet.Cells[row, 8].Value),
                                    StartDate = DateTime.SpecifyKind(worksheet.Cells[row, 9].GetValue<DateTime>(), DateTimeKind.Utc),
                                    DepartmentId = department.Id,
                                    Status = TalentoPlus.Web.Data.Entity.Enums.EmployeeStatus.Active,
                                    EducationLevel = TalentoPlus.Web.Data.Entity.Enums.EducationLevel.Professional
                                };

                                await _employeeService.AddAsync(employee);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error importing row {row}: {ex.Message}");
                                // Continue to next row
                            }

                        }
                    }
                }

                TempData["Success"] = "Importación completada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error importing: {ex.Message}");
                ModelState.AddModelError("", $"Error al importar: {ex.Message}");
                return View();
            }
        }

        // GET: /Employee/DownloadCv/5
        public async Task<IActionResult> DownloadCv(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null) return NotFound();

            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            var document = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);
                    page.Size(QuestPDF.Helpers.PageSizes.A4);
                    page.PageColor(QuestPDF.Helpers.Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text($"Hoja de Vida - {employee.FirstName} {employee.LastName}")
                        .SemiBold().FontSize(20).FontColor(QuestPDF.Helpers.Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, QuestPDF.Infrastructure.Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Spacing(10);

                            x.Item().Text("Datos Personales").Bold().FontSize(16);
                            x.Item().Text($"Documento: {employee.Document}");
                            x.Item().Text($"Email: {employee.Email}");
                            x.Item().Text($"Teléfono: {employee.Phone}");
                            x.Item().Text($"Fecha Nacimiento: {employee.BirthDate.ToShortDateString()}");

                            x.Item().LineHorizontal(1).LineColor(QuestPDF.Helpers.Colors.Grey.Medium);

                            x.Item().Text("Información Laboral").Bold().FontSize(16);
                            x.Item().Text($"Cargo: {employee.Position}");
                            x.Item().Text($"Departamento: {employee.Department?.Name}");
                            x.Item().Text($"Salario: {employee.Salary:C}");
                            x.Item().Text($"Fecha Ingreso: {employee.StartDate.ToShortDateString()}");
                            x.Item().Text($"Estado: {employee.Status}");

                            x.Item().LineHorizontal(1).LineColor(QuestPDF.Helpers.Colors.Grey.Medium);

                            x.Item().Text("Educación").Bold().FontSize(16);
                            x.Item().Text($"Nivel: {employee.EducationLevel}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Generado por TalentoPlus HR Management - ");
                            x.CurrentPageNumber();
                        });
                });
            });

            var stream = new MemoryStream();
            document.GeneratePdf(stream);
            stream.Position = 0;

            return File(stream, "application/pdf", $"CV_{employee.FirstName}_{employee.LastName}.pdf");
        }
        }
    }

