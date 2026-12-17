
using Microsoft.AspNetCore.Identity;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        public bool IniciarSesion(string usuario, string password)
        {
            Usuario? usuarioEncontrado =
                _usuarioRepository.ValidarUsuario(usuario);

            if (usuarioEncontrado == null)
                return false;

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuarioEncontrado,
                usuarioEncontrado.PasswordHash,
                password
            );

            return resultado != PasswordVerificationResult.Failed;
        }

        public bool Registrar(Usuario usuario)
        {
            usuario.PasswordHash = _passwordHasher.HashPassword(
                usuario,
                usuario.Password
            );

            return _usuarioRepository.Registrar(usuario);
        }
    }
}
