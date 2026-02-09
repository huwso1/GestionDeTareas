using GestionDeTareas.Models;

namespace GestionDeTareas.Services.Interfaces
{
    public interface IUsuarioService
    {

        public Task<Usuario> getUsuarioById(int id);
        public Task<List<Usuario>> getAllUsuarios();
        public Task<Usuario> createUsuario(Usuario nuevoUsuario);
        public Task<Usuario> updateUsuario(int id, Usuario usuarioActualizado);
        public Task<Usuario> DeleteUsuarioById(int id);
    }
}
