
namespace SistemaInventario.Web.Models
{
    public class UnidadRecepcion
    {
        public int IdUM { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Abreviatura { get; set; } = string.Empty;

        public int FactorConversion { get; set; }
    }
}
