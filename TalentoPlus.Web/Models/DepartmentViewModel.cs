using System.ComponentModel.DataAnnotations;

namespace TalentoPlus.Web.Models
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del departamento es obligatorio")]
        [StringLength(100)]
        public string Name { get; set; } = null!;
    }
}
