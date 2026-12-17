using System.ComponentModel.DataAnnotations;

namespace SistemaInventario.Web.Models
{
    public class UnidadMedida
    {
        public int IdUM { get; set; }

        [Required(ErrorMessage = "El nombre de la unidad es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La abreviatura es obligatoria.")]
        [StringLength(20, ErrorMessage = "La abreviatura no puede superar los 20 caracteres.")]
        public string Abreviatura { get; set; } = string.Empty;

        public bool Estado { get; set; } = true;
    }
}