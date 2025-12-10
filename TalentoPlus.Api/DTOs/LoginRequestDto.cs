using System.ComponentModel.DataAnnotations;

namespace TalentoPlus.Api.DTOs
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "El documento es requerido")]
        public string Document { get; set; } = null!;

        [Required(ErrorMessage = "El correo es requerido")]
        [EmailAddress(ErrorMessage = "El correo no es válido")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "La contraseña es requerida")]
        public string Password { get; set; } = null!;
    }
}
