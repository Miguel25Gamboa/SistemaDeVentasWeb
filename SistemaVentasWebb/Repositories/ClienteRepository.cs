using SistemaVentasWebb.Models;
using SistemaVentasWebb.Repositories.Interfaces;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace SistemaVentasWebb.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly SISTEMA_VENTASZSEntities1 _context;

        public ClienteRepository(SISTEMA_VENTASZSEntities1 context)
        {
            _context = context;
        }

        public IEnumerable<CLIENTE> GetAll()
        {
            return _context.CLIENTE.ToList();  // Obtener todos los clientes
        }

        public CLIENTE GetById(int id)
        {
            return _context.CLIENTE.Find(id);  // Obtener un cliente por ID
        }

        public void Add(CLIENTE cliente)
        {
            _context.CLIENTE.Add(cliente);  // Agregar un nuevo cliente
        }

        public void Update(CLIENTE cliente)
        {
            _context.Entry(cliente).State = EntityState.Modified;  // Actualizar cliente
        }

        public void Delete(int id)
        {
            var cliente = _context.CLIENTE.Find(id);  // Buscar el cliente por ID
            if (cliente != null)
                _context.CLIENTE.Remove(cliente);  // Eliminar el cliente
        }
    }
}
