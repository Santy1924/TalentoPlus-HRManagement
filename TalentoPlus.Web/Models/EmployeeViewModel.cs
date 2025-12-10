using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using TalentoPlus.Web.Data.Entity.Enums;


namespace TalentoPlus.Web.Models
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }

        // Datos de Persona
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "El documento es obligatorio")]
        public string Document { get; set; } = null!;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        public DateTime BirthDate { get; set; }

        // Datos del empleado
        [Required(ErrorMessage = "El cargo es obligatorio")]
        public string Position { get; set; } = null!;

        [Range(1, 9999999, ErrorMessage = "El salario debe ser mayor que 0")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "La fecha de inicio es obligatoria")]
        public DateTime StartDate { get; set; }

        public EducationLevel EducationLevel { get; set; }

        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

        // Relación
        [Required(ErrorMessage = "Debe asignar un departamento")]
        public int DepartmentId { get; set; }

        // Para el dropdown en la vista
        public IEnumerable<SelectListItem>? Departments { get; set; }
    }
}
