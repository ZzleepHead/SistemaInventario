using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IUsuarioService
    {
        bool IniciarSesion(string usuario, string password);

        bool Registrar(Usuario usuario);
    }
}