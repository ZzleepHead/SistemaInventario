
namespace SistemaInventario.Web.Models
{
    public class Ubicacion
    {
        public int IdUbicacion { get; set; }

        public int? IdPasillo { get; set; }

        public int? NumeroUbicacion { get; set; }

        public int? Nivel { get; set; }

        public bool Estado { get; set; }

        public string? TipoUbicacion { get; set; }

        public string? CodigoEspecial { get; set; }

        public string? CodigoUbicacion { get; set; }
    }
}
