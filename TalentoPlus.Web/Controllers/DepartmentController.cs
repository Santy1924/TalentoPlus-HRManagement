using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Web.Data.Entity;
using TalentoPlus.Web.Models;
using TalentoPlus.Web.Services.Interfaces;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;

namespace TalentoPlus.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _service;

        public DepartmentController(IDepartmentService service)
        {
            _service = service;
        }

        // GET: /Department
        public async Task<IActionResult> Index()
        {
            var list = await _service.GetAllAsync();
            var vm = list.Select(d => new DepartmentViewModel
            {
                Id = d.Id,
                Name = d.Name
            }).ToList();

            return View(vm);
        }

        // GET: /Department/Create
        public IActionResult Create() => View(new DepartmentViewModel());

        // POST: /Department/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepartmentViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var entity = new Department
                {
                    Name = model.Name
                };

                await _service.AddAsync(entity);
                TempData["Success"] = "Departamento creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // TODO: logger.LogError(ex, "Error creando departamento");
                ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el departamento.");
                return View(model);
            }
        }

        // GET: /Department/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();

            var vm = new DepartmentViewModel
            {
                Id = entity.Id,
                Name = entity.Name
            };

            return View(vm);
        }

        // POST: /Department/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DepartmentViewModel model)
        {
            if (id != model.Id) return BadRequest();

            if (!ModelState.IsValid) return View(model);

            try
            {
                var entity = await _service.GetByIdAsync(id);
                if (entity == null) return NotFound();

                entity.Name = model.Name;
                await _service.UpdateAsync(entity);

                TempData["Success"] = "Departamento actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // TODO: logger.LogError(ex, "Error actualizando departamento");
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el departamento.");
                return View(model);
            }
        }

        // GET: /Department/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();

            var vm = new DepartmentViewModel
            {
                Id = entity.Id,
                Name = entity.Name
            };

            return View(vm);
        }

        // GET: /Department/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();

            var vm = new DepartmentViewModel
            {
                Id = entity.Id,
                Name = entity.Name
            };

            return View(vm);
        }

        // POST: /Department/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                TempData["Success"] = "Departamento eliminado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // TODO: logger.LogError(ex, "Error eliminando departamento");
                TempData["Error"] = "No se pudo eliminar el departamento. Verifique dependencias.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
