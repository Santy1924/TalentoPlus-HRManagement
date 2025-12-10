using System.ComponentModel.DataAnnotations;

namespace TalentoPlus.Api.DTOs
{
    public class RegisterEmployeeDto
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "El apellido es requerido")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "El documento es requerido")]
        public string Document { get; set; } = null!;

        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "El correo no es válido")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "El teléfono es requerido")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "La fecha de nacimiento es requerida")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "El cargo es requerido")]
        public string Position { get; set; } = null!;

        [Required(ErrorMessage = "El departamento es requerido")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string Password { get; set; } = null!;
    }
}
