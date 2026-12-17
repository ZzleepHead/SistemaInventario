using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario? ValidarUsuario(string usuario);

        bool Registrar(Usuario usuario);
    }
}
