using SistemaVentasWebb.Models;
using SistemaVentasWebb.Repositories.Interfaces;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace SistemaVentasWebb.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly SISTEMA_VENTASZSEntities1 _context;

        public UsuarioRepository(SISTEMA_VENTASZSEntities1 context)
        {
            _context = context;
        }

        public IEnumerable<USUARIO> GetAll()
        {
            return _context.USUARIO.ToList();
        }

        public USUARIO GetById(int id)
        {
            return _context.USUARIO.Find(id);
        }

        public void Add(USUARIO usuario)
        {
            _context.USUARIO.Add(usuario);
        }

        public void Update(USUARIO usuario)
        {
            // Verificar si la entidad ya está siendo rastreada por el contexto
            var existingUsuario = _context.USUARIO.Find(usuario.IdUsuario);

            if (existingUsuario != null)
            {
                // Si la entidad ya está en el contexto, solo la actualizamos
                _context.Entry(existingUsuario).CurrentValues.SetValues(usuario);
            }
            else
            {
                // Si no está en el contexto, la adjuntamos manualmente y la marcamos como modificada
                _context.USUARIO.Attach(usuario);
                _context.Entry(usuario).State = EntityState.Modified;
            }

            _context.SaveChanges();
        }


        public void Delete(int id)
        {
            var usuario = _context.USUARIO.Find(id);
            if (usuario != null)
                _context.USUARIO.Remove(usuario);
        }
    }
}
