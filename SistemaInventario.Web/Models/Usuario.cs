
using System.ComponentModel.DataAnnotations;

namespace SistemaInventario.Web.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "Ingrese su usuario.")]
        public string UsuarioLogin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su contraseña.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string NombreCompleto { get; set; } = string.Empty;

        public bool Estado { get; set; }
    }
}
