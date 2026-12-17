using System.ComponentModel.DataAnnotations;

namespace SistemaInventario.Web.Models
{
    public class Proveedor
    {
        public int IdProveedor { get; set; }

        public string CodigoProveedor { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecciona el tipo de proveedor.")]
        public string TipoProveedor { get; set; } = "LOCAL";

        [RegularExpression(@"^\d{11}$",
            ErrorMessage = "El RUC debe contener exactamente 11 dígitos.")]
        public string? RUC { get; set; }

        [StringLength(30,
            ErrorMessage = "La identificación fiscal no puede superar los 30 caracteres.")]
        public string? IdentificacionFiscal { get; set; }

        [Required(ErrorMessage = "La razón social es obligatoria.")]
        [StringLength(200,
            ErrorMessage = "La razón social no puede superar los 200 caracteres.")]
        public string RazonSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "El país es obligatorio.")]
        [StringLength(80)]
        public string Pais { get; set; } = "PERU";

        [StringLength(200)]
        public string? Direccion { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
        [StringLength(120)]
        public string? Correo { get; set; }

        public bool Estado { get; set; } = true;

        public DateTime FechaRegistro { get; set; }
    }
}