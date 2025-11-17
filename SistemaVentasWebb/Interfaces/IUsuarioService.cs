using SistemaVentasWebb.Models;
using System.Collections.Generic;

namespace SistemaVentasWebb.Interfaces
{
    public interface IUsuarioService
    {
        IEnumerable<USUARIO> ObtenerUsuarios();
        USUARIO ObtenerUsuario(int id);
        void CrearUsuario(USUARIO usuario);
        void ActualizarUsuario(USUARIO usuario);
        void EliminarUsuario(int id);
    }
}
