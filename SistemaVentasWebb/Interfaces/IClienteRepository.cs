using SistemaVentasWebb.Models;
using System.Collections.Generic;

namespace SistemaVentasWebb.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        IEnumerable<CLIENTE> GetAll();          // Obtener todos los clientes
        CLIENTE GetById(int id);                // Obtener un cliente por ID
        void Add(CLIENTE cliente);              // Agregar un cliente
        void Update(CLIENTE cliente);           // Actualizar un cliente
        void Delete(int id);                    // Eliminar un cliente
    }
}
