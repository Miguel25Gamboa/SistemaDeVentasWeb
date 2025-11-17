using SistemaVentasWebb.Models;
using System.Collections.Generic;

namespace SistemaVentasWebb.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        IEnumerable<USUARIO> GetAll();
        USUARIO GetById(int id);
        void Add(USUARIO usuario);
        void Update(USUARIO usuario);
        void Delete(int id);
    }
}
