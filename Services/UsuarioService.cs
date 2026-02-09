using GestionDeTareas.Models;
using GestionDeTareas.Services.Interfaces;

namespace GestionDeTareas.Services
{
    public class UsuarioService : IUsuarioService
    {
        Task<Usuario> IUsuarioService.createUsuario(Usuario nuevoUsuario)
        {
            throw new NotImplementedException();
        }

        Task<Usuario> IUsuarioService.DeleteUsuarioById(int id)
        {
            throw new NotImplementedException();
        }

        Task<List<Usuario>> IUsuarioService.getAllUsuarios()
        {
            throw new NotImplementedException();
        }

        Task<Usuario> IUsuarioService.getUsuarioById(int id)
        {
            throw new NotImplementedException();
        }

        Task<Usuario> IUsuarioService.updateUsuario(int id, Usuario usuarioActualizado)
        {
            throw new NotImplementedException();
        }
    }
}
